using BillingSuite.Helpers;
using BillingSuite.ViewModels;

namespace BillingSuite.Pages;

public partial class InvoicesPage : ContentPage
{
    private readonly InvoicesViewModel _viewModel;

    public InvoicesPage()
    {
        InitializeComponent();
        _viewModel = ServiceHelper.GetService<InvoicesViewModel>();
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
