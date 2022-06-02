using BillingSuite.Models;
using BillingSuite.Repositories;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BillingSuite.ViewModels;

public partial class ProductEditorViewModel : ObservableObject
{
    private readonly ProductRepository _productRepository;

    [ObservableProperty]
    private Product _model = new();

    [ObservableProperty]
    private bool _isNew;

    [ObservableProperty]
    private bool _isBusy;

    public ProductEditorViewModel(ProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task InitializeAsync(int? productId = null)
    {
        if (productId.HasValue)
        {
            var product = await _productRepository.GetByIdAsync(productId.Value).ConfigureAwait(false);
            if (product != null)
            {
                Model = Clone(product);
                IsNew = false;
                return;
            }
        }

        Model = new Product();
        IsNew = true;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (IsBusy)
        {
            return;
        }

        try
        {
            IsBusy = true;

            if (IsNew)
            {
                Model.CreatedAt = DateTime.UtcNow;
                Model.UpdatedAt = DateTime.UtcNow;
                await _productRepository.InsertAsync(Model).ConfigureAwait(false);
            }
            else
            {
                Model.UpdatedAt = DateTime.UtcNow;
                await _productRepository.UpdateAsync(Model).ConfigureAwait(false);
            }

            await Shell.Current.GoToAsync("..").ConfigureAwait(false);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private static Product Clone(Product product) => new()
    {
        Id = product.Id,
        Sku = product.Sku,
        Name = product.Name,
        Description = product.Description,
        UnitPrice = product.UnitPrice,
        CreatedAt = product.CreatedAt,
        UpdatedAt = product.UpdatedAt
    };
}
