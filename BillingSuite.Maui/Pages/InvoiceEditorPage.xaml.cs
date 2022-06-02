using BillingSuite.Helpers;
using BillingSuite.ViewModels;

namespace BillingSuite.Pages;

public partial class InvoiceEditorPage : ContentPage, IQueryAttributable
{
    private readonly InvoiceEditorViewModel _viewModel;

    public InvoiceEditorPage()
    {
        InitializeComponent();
        _viewModel = ServiceHelper.GetService<InvoiceEditorViewModel>();
        BindingContext = _viewModel;
    }

    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        int? invoiceId = null;
        if (query.TryGetValue("invoiceId", out var value) && int.TryParse(value?.ToString(), out var parsed))
        {
            invoiceId = parsed;
        }

        await _viewModel.InitializeAsync(invoiceId);
        Title = _viewModel.IsNew ? "Nouvelle facture" : $"Facture {_viewModel.Model.Number}";
    }
}
