using BillingSuite.Helpers;
using BillingSuite.ViewModels;

namespace BillingSuite.Pages;

public partial class DashboardPage : ContentPage
{
    private readonly DashboardViewModel _viewModel;

    public DashboardPage()
    {
        InitializeComponent();
        _viewModel = ServiceHelper.GetService<DashboardViewModel>();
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
