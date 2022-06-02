using System.Collections.ObjectModel;
using System.Linq;
using BillingSuite.Models;
using BillingSuite.Repositories;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BillingSuite.ViewModels;

public partial class InvoiceEditorViewModel : ObservableObject
{
    private readonly InvoiceRepository _invoiceRepository;
    private readonly InvoiceDetailRepository _invoiceDetailRepository;
    private readonly ClientRepository _clientRepository;
    private readonly ProductRepository _productRepository;

    [ObservableProperty]
    private Invoice _model = new();

    [ObservableProperty]
    private bool _isNew;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private Client? _selectedClient;

    [ObservableProperty]
    private Product? _selectedProduct;

    [ObservableProperty]
    private int _quantity = 1;

    [ObservableProperty]
    private decimal _discount;

    [ObservableProperty]
    private decimal _total;

    public ObservableCollection<Client> Clients { get; } = new();
    public ObservableCollection<Product> Products { get; } = new();
    public ObservableCollection<InvoiceLineItem> Lines { get; } = new();

    public InvoiceEditorViewModel(
        InvoiceRepository invoiceRepository,
        InvoiceDetailRepository invoiceDetailRepository,
        ClientRepository clientRepository,
        ProductRepository productRepository)
    {
        _invoiceRepository = invoiceRepository;
        _invoiceDetailRepository = invoiceDetailRepository;
        _clientRepository = clientRepository;
        _productRepository = productRepository;
    }

    public async Task InitializeAsync(int? invoiceId = null)
    {
        if (IsBusy)
        {
            return;
        }

        try
        {
            IsBusy = true;
            Clients.Clear();
            Products.Clear();
            Lines.Clear();

            var clients = await _clientRepository.GetAllAsync().ConfigureAwait(false);
            foreach (var client in clients)
            {
                Clients.Add(client);
            }

            var products = await _productRepository.GetAllAsync().ConfigureAwait(false);
            foreach (var product in products)
            {
                Products.Add(product);
            }

            if (invoiceId.HasValue)
            {
                var invoice = await _invoiceRepository.GetCompleteAsync(invoiceId.Value).ConfigureAwait(false);
                if (invoice != null)
                {
                    Model = invoice;
                    SelectedClient = Clients.FirstOrDefault(c => c.Id == invoice.ClientId);
                    var details = await _invoiceDetailRepository.GetForInvoiceAsync(invoice.Id).ConfigureAwait(false);
                    foreach (var detail in details)
                    {
                        var product = Products.FirstOrDefault(prod => prod.Id == detail.ProductId);
                        if (product != null)
                        {
                            Lines.Add(new InvoiceLineItem(detail, product));
                        }
                    }
                }

                IsNew = false;
            }
            else
            {
                Model = new Invoice
                {
                    IssueDate = DateTime.Today,
                    DueDate = DateTime.Today.AddDays(30),
                    Number = await _invoiceRepository.GenerateNextInvoiceNumberAsync().ConfigureAwait(false),
                    Status = "Brouillon"
                };
                IsNew = true;
            }

            UpdateTotal();
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (IsBusy || SelectedClient == null)
        {
            return;
        }

        try
        {
            IsBusy = true;

            Model.ClientId = SelectedClient.Id;
            Model.UpdatedAt = DateTime.UtcNow;
            Model.TotalAmount = Lines.Sum(line => line.LineTotal);

            if (IsNew)
            {
                Model.CreatedAt = DateTime.UtcNow;
                await _invoiceRepository.InsertAsync(Model).ConfigureAwait(false);
            }
            else
            {
                await _invoiceRepository.UpdateAsync(Model).ConfigureAwait(false);
                var existing = await _invoiceDetailRepository.GetForInvoiceAsync(Model.Id).ConfigureAwait(false);
                foreach (var detail in existing)
                {
                    await _invoiceDetailRepository.DeleteAsync(detail).ConfigureAwait(false);
                }
            }

            foreach (var line in Lines)
            {
                line.Detail.InvoiceId = Model.Id;
                await _invoiceDetailRepository.InsertAsync(line.Detail).ConfigureAwait(false);
            }

            await Shell.Current.GoToAsync("..").ConfigureAwait(false);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void RemoveLine(InvoiceLineItem line)
    {
        if (line == null)
        {
            return;
        }

        Lines.Remove(line);
        UpdateTotal();
    }

    [RelayCommand]
    private void AddLine()
    {
        if (SelectedProduct == null || Quantity <= 0)
        {
            return;
        }

        var detail = new InvoiceDetail
        {
            ProductId = SelectedProduct.Id,
            Quantity = Quantity,
            UnitPrice = SelectedProduct.UnitPrice,
            Discount = Discount
        };

        Lines.Add(new InvoiceLineItem(detail, SelectedProduct));
        Quantity = 1;
        Discount = 0;
        UpdateTotal();
    }

    private void UpdateTotal()
    {
        Total = Lines.Sum(line => line.LineTotal);
    }
}

public sealed class InvoiceLineItem : ObservableObject
{
    public InvoiceDetail Detail { get; }
    public Product Product { get; }

    public int Quantity
    {
        get => Detail.Quantity;
        set
        {
            if (Detail.Quantity != value)
            {
                Detail.Quantity = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(LineTotal));
            }
        }
    }

    public decimal UnitPrice
    {
        get => Detail.UnitPrice;
        set
        {
            if (Detail.UnitPrice != value)
            {
                Detail.UnitPrice = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(LineTotal));
            }
        }
    }

    public decimal Discount
    {
        get => Detail.Discount;
        set
        {
            if (Detail.Discount != value)
            {
                Detail.Discount = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(LineTotal));
            }
        }
    }

    public decimal LineTotal => Detail.LineTotal;

    public InvoiceLineItem(InvoiceDetail detail, Product product)
    {
        Detail = detail;
        Product = product;
    }
}
