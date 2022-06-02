using BillingSuite.Helpers;
using BillingSuite.ViewModels;

namespace BillingSuite.Pages;

public partial class ProductsPage : ContentPage
{
    private readonly ProductsViewModel _viewModel;

    public ProductsPage()
    {
        InitializeComponent();
        _viewModel = ServiceHelper.GetService<ProductsViewModel>();
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (!_viewModel.IsBusy)
        {
            await _viewModel.RefreshCommand.ExecuteAsync(null);
        }
    }
}
