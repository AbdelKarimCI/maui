using System.Collections.ObjectModel;
using BillingSuite.Models;
using BillingSuite.Pages;
using BillingSuite.Repositories;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BillingSuite.ViewModels;

public partial class ProductsViewModel : ViewModelBase
{
    private readonly ProductRepository _productRepository;
    private readonly IAsyncRelayCommand _refreshCommand;

    public ObservableCollection<Product> Items { get; } = new();

    [ObservableProperty]
    private string _searchTerm = string.Empty;

    public ProductsViewModel(ProductRepository productRepository)
    {
        _productRepository = productRepository;
        Title = "Produits";
        _refreshCommand = new AsyncRelayCommand(LoadAsync, () => !IsBusy);
    }

    public override IAsyncRelayCommand RefreshCommand => _refreshCommand;

    [RelayCommand]
    private async Task GoToCreateAsync()
    {
        await Shell.Current.GoToAsync(nameof(ProductEditorPage)).ConfigureAwait(false);
    }

    [RelayCommand]
    private async Task GoToEditAsync(Product product)
    {
        if (product == null)
        {
            return;
        }

        var route = $"{nameof(ProductEditorPage)}?productId={product.Id}";
        await Shell.Current.GoToAsync(route).ConfigureAwait(false);
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        await LoadAsync().ConfigureAwait(false);
    }

    [RelayCommand]
    private async Task DeleteAsync(Product product)
    {
        if (product == null)
        {
            return;
        }

        await _productRepository.DeleteAsync(product).ConfigureAwait(false);
        await LoadAsync().ConfigureAwait(false);
    }

    private async Task LoadAsync()
    {
        if (IsBusy)
        {
            return;
        }

        try
        {
            IsBusy = true;
            _refreshCommand.NotifyCanExecuteChanged();
            Items.Clear();

            var results = await _productRepository.SearchAsync(SearchTerm).ConfigureAwait(false);
            foreach (var product in results)
            {
                Items.Add(product);
            }
        }
        finally
        {
            IsBusy = false;
            _refreshCommand.NotifyCanExecuteChanged();
        }
    }
}
