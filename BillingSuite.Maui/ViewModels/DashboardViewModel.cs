using System;
using BillingSuite.Repositories;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Linq;

namespace BillingSuite.ViewModels;

public partial class DashboardViewModel : ViewModelBase
{
    private readonly ClientRepository _clientRepository;
    private readonly ProductRepository _productRepository;
    private readonly InvoiceRepository _invoiceRepository;

    [ObservableProperty]
    private int _clientsCount;

    [ObservableProperty]
    private int _productsCount;

    [ObservableProperty]
    private int _invoicesCount;

    [ObservableProperty]
    private decimal _monthlyRevenue;

    [ObservableProperty]
    private decimal _outstandingBalance;

    [ObservableProperty]
    private decimal _totalRevenue;

    [ObservableProperty]
    private decimal _averageInvoiceValue;

    [ObservableProperty]
    private int _draftInvoices;

    [ObservableProperty]
    private int _sentInvoices;

    [ObservableProperty]
    private int _paidInvoices;

    [ObservableProperty]
    private int _overdueInvoices;

    private readonly IAsyncRelayCommand _refreshCommand;

    public DashboardViewModel(ClientRepository clientRepository, ProductRepository productRepository, InvoiceRepository invoiceRepository)
    {
        _clientRepository = clientRepository;
        _productRepository = productRepository;
        _invoiceRepository = invoiceRepository;
        Title = "Tableau de bord";
        _refreshCommand = new AsyncRelayCommand(LoadAsync, () => !IsBusy);
    }

    public override IAsyncRelayCommand RefreshCommand => _refreshCommand;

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

            var clients = await _clientRepository.GetAllAsync().ConfigureAwait(false);
            var products = await _productRepository.GetAllAsync().ConfigureAwait(false);
            var invoices = await _invoiceRepository.GetWithTotalsAsync().ConfigureAwait(false);
            var today = DateTime.Today;
            var invoiceCount = invoices.Count;
            var totalRevenue = invoices.Sum(invoice => invoice.TotalAmount);

            ClientsCount = clients.Count;
            ProductsCount = products.Count;
            InvoicesCount = invoiceCount;
            TotalRevenue = totalRevenue;
            MonthlyRevenue = invoices
                .Where(invoice => invoice.IssueDate.Month == today.Month && invoice.IssueDate.Year == today.Year)
                .Sum(invoice => invoice.TotalAmount);
            OutstandingBalance = invoices
                .Where(invoice => !IsPaidStatus(invoice.Status))
                .Sum(invoice => invoice.TotalAmount);
            AverageInvoiceValue = invoiceCount == 0 ? 0m : Math.Round(totalRevenue / invoiceCount, 2);
            DraftInvoices = invoices.Count(invoice => IsDraftStatus(invoice.Status));
            SentInvoices = invoices.Count(invoice => IsSentStatus(invoice.Status));
            PaidInvoices = invoices.Count(invoice => IsPaidStatus(invoice.Status));
            OverdueInvoices = invoices.Count(invoice => invoice.DueDate.Date < today && !IsPaidStatus(invoice.Status));
        }
        finally
        {
            IsBusy = false;
            _refreshCommand.NotifyCanExecuteChanged();
        }
    }

    private static bool IsDraftStatus(string? status) => ContainsKeyword(status, "draft", "brouillon");

    private static bool IsSentStatus(string? status) => ContainsKeyword(status, "envoy", "sent");

    private static bool IsPaidStatus(string? status) => ContainsKeyword(status, "pay");

    private static bool ContainsKeyword(string? status, params string[] keywords)
    {
        if (string.IsNullOrWhiteSpace(status))
        {
            return false;
        }

        foreach (var keyword in keywords)
        {
            if (status.IndexOf(keyword, StringComparison.InvariantCultureIgnoreCase) >= 0)
            {
                return true;
            }
        }

        return false;
    }
}
