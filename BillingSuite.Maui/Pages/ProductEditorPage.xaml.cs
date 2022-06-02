using BillingSuite.Helpers;
using BillingSuite.ViewModels;

namespace BillingSuite.Pages;

public partial class ProductEditorPage : ContentPage, IQueryAttributable
{
    private readonly ProductEditorViewModel _viewModel;

    public ProductEditorPage()
    {
        InitializeComponent();
        _viewModel = ServiceHelper.GetService<ProductEditorViewModel>();
        BindingContext = _viewModel;
    }

    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        int? productId = null;
        if (query.TryGetValue("productId", out var value) && int.TryParse(value?.ToString(), out var parsed))
        {
            productId = parsed;
        }

        await _viewModel.InitializeAsync(productId);
        Title = _viewModel.IsNew ? "Nouveau produit" : "Modifier le produit";
    }
}
