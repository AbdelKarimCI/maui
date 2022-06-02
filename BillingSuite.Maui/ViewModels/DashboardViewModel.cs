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

            ClientsCount = clients.Count;
            ProductsCount = products.Count;
            InvoicesCount = invoices.Count;
            MonthlyRevenue = invoices
                .Where(invoice => invoice.IssueDate.Month == DateTime.Today.Month && invoice.IssueDate.Year == DateTime.Today.Year)
                .Sum(invoice => invoice.TotalAmount);
            OutstandingBalance = invoices
                .Where(invoice => !string.Equals(invoice.Status, "Payée", StringComparison.OrdinalIgnoreCase))
                .Sum(invoice => invoice.TotalAmount);
        }
        finally
        {
            IsBusy = false;
            _refreshCommand.NotifyCanExecuteChanged();
        }
    }
}
