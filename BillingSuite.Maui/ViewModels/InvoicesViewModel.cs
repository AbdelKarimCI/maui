using System.Collections.ObjectModel;
using System.Linq;
using BillingSuite.Models;
using BillingSuite.Pages;
using BillingSuite.Repositories;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BillingSuite.ViewModels;

public partial class InvoicesViewModel : ViewModelBase
{
    private readonly InvoiceRepository _invoiceRepository;
    private readonly ClientRepository _clientRepository;
    private readonly InvoiceDetailRepository _invoiceDetailRepository;
    private readonly ProductRepository _productRepository;
    private readonly IAsyncRelayCommand _refreshCommand;

    public ObservableCollection<InvoiceSummary> Items { get; } = new();

    [ObservableProperty]
    private string _searchTerm = string.Empty;

    public InvoicesViewModel(
        InvoiceRepository invoiceRepository,
        ClientRepository clientRepository,
        InvoiceDetailRepository invoiceDetailRepository,
        ProductRepository productRepository)
    {
        _invoiceRepository = invoiceRepository;
        _clientRepository = clientRepository;
        _invoiceDetailRepository = invoiceDetailRepository;
        _productRepository = productRepository;
        Title = "Factures";
        _refreshCommand = new AsyncRelayCommand(LoadAsync, () => !IsBusy);
    }

    public override IAsyncRelayCommand RefreshCommand => _refreshCommand;

    [RelayCommand]
    private async Task GoToCreateAsync()
    {
        await Shell.Current.GoToAsync(nameof(InvoiceEditorPage)).ConfigureAwait(false);
    }

    [RelayCommand]
    private async Task OpenAsync(InvoiceSummary summary)
    {
        if (summary == null)
        {
            return;
        }

        var route = $"{nameof(InvoiceEditorPage)}?invoiceId={summary.Invoice.Id}";
        await Shell.Current.GoToAsync(route).ConfigureAwait(false);
    }

    [RelayCommand]
    private async Task DeleteAsync(InvoiceSummary summary)
    {
        if (summary == null)
        {
            return;
        }

        var invoice = summary.Invoice;
        var details = await _invoiceDetailRepository.GetForInvoiceAsync(invoice.Id).ConfigureAwait(false);
        foreach (var detail in details)
        {
            await _invoiceDetailRepository.DeleteAsync(detail).ConfigureAwait(false);
        }

        await _invoiceRepository.DeleteAsync(invoice).ConfigureAwait(false);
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

            var invoices = await _invoiceRepository.GetWithTotalsAsync().ConfigureAwait(false);
            var clients = await _clientRepository.GetAllAsync().ConfigureAwait(false);
            var clientsLookup = clients.ToDictionary(client => client.Id);

            IEnumerable<Invoice> filtered = invoices;
            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                filtered = filtered.Where(invoice =>
                    invoice.Number.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                    (clientsLookup.TryGetValue(invoice.ClientId, out var client) && client.FullName.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase)));
            }

            foreach (var invoice in filtered)
            {
                if (!clientsLookup.TryGetValue(invoice.ClientId, out var client))
                {
                    continue;
                }

                Items.Add(new InvoiceSummary
                {
                    Invoice = invoice,
                    Client = client,
                    Total = invoice.TotalAmount
                });
            }
        }
        finally
        {
            IsBusy = false;
            _refreshCommand.NotifyCanExecuteChanged();
        }
    }
}
