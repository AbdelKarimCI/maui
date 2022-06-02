using BillingSuite.Helpers;
using BillingSuite.ViewModels;

namespace BillingSuite.Pages;

public partial class ClientEditorPage : ContentPage, IQueryAttributable
{
    private readonly ClientEditorViewModel _viewModel;

    public ClientEditorPage()
    {
        InitializeComponent();
        _viewModel = ServiceHelper.GetService<ClientEditorViewModel>();
        BindingContext = _viewModel;
    }

    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        int? clientId = null;
        if (query.TryGetValue("clientId", out var value) && int.TryParse(value?.ToString(), out var parsed))
        {
            clientId = parsed;
        }

        await _viewModel.InitializeAsync(clientId);
        Title = _viewModel.IsNew ? "Nouveau client" : "Modifier le client";
    }
}
