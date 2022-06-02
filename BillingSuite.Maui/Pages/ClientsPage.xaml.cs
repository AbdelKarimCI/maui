using BillingSuite.Helpers;
using BillingSuite.ViewModels;

namespace BillingSuite.Pages;

public partial class ClientsPage : ContentPage
{
    private readonly ClientsViewModel _viewModel;

    public ClientsPage()
    {
        InitializeComponent();
        _viewModel = ServiceHelper.GetService<ClientsViewModel>();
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
