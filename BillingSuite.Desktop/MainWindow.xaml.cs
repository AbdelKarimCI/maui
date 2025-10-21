using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BillingSuite.Domain.Abstractions;
using BillingSuite.Domain.Repositories;
using BillingSuite.Models;

namespace BillingSuite.Desktop;

public partial class MainWindow : Window
{
    private readonly IBillingRepository _repository = new InMemoryBillingRepository();

    public ObservableCollection<Client> Clients { get; } = new();
    public ObservableCollection<Product> Products { get; } = new();
    public ObservableCollection<Invoice> Invoices { get; } = new();
    public ObservableCollection<InvoiceDetail> InvoiceDetails { get; } = new();

    private int _editingClientId;
    private int _editingProductId;
    private int _editingInvoiceId;

    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;

        ClientsGrid.ItemsSource = Clients;
        ProductsGrid.ItemsSource = Products;
        InvoicesGrid.ItemsSource = Invoices;
        InvoiceDetailsGrid.ItemsSource = InvoiceDetails;

        Loaded += async (_, _) => await InitializeAsync();
    }

    private async Task InitializeAsync()
    {
        await LoadClientsAsync();
        await LoadProductsAsync();
        await LoadInvoicesAsync();
        PopulateClientCombo();
        PopulateProductCombo();
        ResetClientForm();
        ResetProductForm();
        ResetInvoiceForm();
        await UpdateSummaryAsync();
    }

    private async Task LoadClientsAsync()
    {
        var clients = await _repository.GetClientsAsync();
        Clients.Clear();
        foreach (var client in clients)
        {
            Clients.Add(client);
        }
        PopulateClientCombo();
    }

    private async Task LoadProductsAsync()
    {
        var products = await _repository.GetProductsAsync();
        Products.Clear();
        foreach (var product in products)
        {
            Products.Add(product);
        }
        PopulateProductCombo();
    }

    private async Task LoadInvoicesAsync()
    {
        var invoices = await _repository.GetInvoicesAsync(includeDetails: false);
        Invoices.Clear();
        foreach (var invoice in invoices)
        {
            Invoices.Add(invoice);
        }
    }

    private async Task UpdateSummaryAsync()
    {
        var summary = await _repository.GetSummaryAsync();
        SummaryClientsTextBlock.Text = $"Clients: {summary.ClientCount}";
        SummaryProductsTextBlock.Text = $"Produits: {summary.ProductCount}";
        SummaryInvoicesTextBlock.Text =
            $"Factures: {summary.InvoiceCount} (Brouillon {summary.DraftInvoices} | Envoyee {summary.SentInvoices} | Payee {summary.PaidInvoices} | Retard {summary.OverdueInvoices})";
        SummaryRevenueTextBlock.Text = $"Chiffre mois: {summary.RevenueThisMonth.ToString(\"C\", CultureInfo.CurrentCulture)}";
        SummaryOutstandingTextBlock.Text = $"Impayes: {summary.OutstandingBalance.ToString(\"C\", CultureInfo.CurrentCulture)}";
        SummaryGeneratedTextBlock.Text = $"Synthese: {summary.GeneratedAtUtc:yyyy-MM-dd HH:mm}";
    }

    private void PopulateClientCombo()
    {
        InvoiceClientComboBox.ItemsSource = Clients;
        InvoiceClientComboBox.SelectedValuePath = nameof(Client.Id);
        InvoiceClientComboBox.DisplayMemberPath = nameof(Client.FullName);
    }

    private void PopulateProductCombo()
    {
        DetailProductComboBox.ItemsSource = Products;
        DetailProductComboBox.SelectedValuePath = nameof(Product.Id);
        DetailProductComboBox.DisplayMemberPath = nameof(Product.Name);
    }

    private async void SaveClientButton_Click(object sender, RoutedEventArgs e)
    {
        var client = new Client
        {
            Id = _editingClientId,
            FullName = ClientFullNameTextBox.Text,
            Email = ClientEmailTextBox.Text,
            Phone = ClientPhoneTextBox.Text,
            Address = ClientAddressTextBox.Text
        };

        await _repository.SaveClientAsync(client);
        await LoadClientsAsync();
        ResetClientForm();
        await UpdateSummaryAsync();
    }

    private async void DeleteClientButton_Click(object sender, RoutedEventArgs e)
    {
        if (_editingClientId == 0)
        {
            return;
        }

        await _repository.DeleteClientAsync(_editingClientId);
        await LoadClientsAsync();
        ResetClientForm();
        await UpdateSummaryAsync();
    }

    private void ResetClientButton_Click(object sender, RoutedEventArgs e) => ResetClientForm();

    private void ResetClientForm()
    {
        _editingClientId = 0;
        ClientFullNameTextBox.Text = string.Empty;
        ClientEmailTextBox.Text = string.Empty;
        ClientPhoneTextBox.Text = string.Empty;
        ClientAddressTextBox.Text = string.Empty;
        ClientsGrid.UnselectAll();
    }

    private void ClientsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ClientsGrid.SelectedItem is Client client)
        {
            _editingClientId = client.Id;
            ClientFullNameTextBox.Text = client.FullName;
            ClientEmailTextBox.Text = client.Email;
            ClientPhoneTextBox.Text = client.Phone;
            ClientAddressTextBox.Text = client.Address;
        }
    }

    private async void SaveProductButton_Click(object sender, RoutedEventArgs e)
    {
        var product = new Product
        {
            Id = _editingProductId,
            Sku = ProductSkuTextBox.Text,
            Name = ProductNameTextBox.Text,
            Description = ProductDescriptionTextBox.Text,
            UnitPrice = decimal.TryParse(ProductPriceTextBox.Text, CultureInfo.InvariantCulture, out var price) ? price : 0m
        };

        await _repository.SaveProductAsync(product);
        await LoadProductsAsync();
        ResetProductForm();
        await UpdateSummaryAsync();
    }

    private async void DeleteProductButton_Click(object sender, RoutedEventArgs e)
    {
        if (_editingProductId == 0)
        {
            return;
        }

        await _repository.DeleteProductAsync(_editingProductId);
        await LoadProductsAsync();
        ResetProductForm();
        await UpdateSummaryAsync();
    }

    private void ResetProductButton_Click(object sender, RoutedEventArgs e) => ResetProductForm();

    private void ResetProductForm()
    {
        _editingProductId = 0;
        ProductSkuTextBox.Text = string.Empty;
        ProductNameTextBox.Text = string.Empty;
        ProductDescriptionTextBox.Text = string.Empty;
        ProductPriceTextBox.Text = string.Empty;
        ProductsGrid.UnselectAll();
    }

    private void ProductsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ProductsGrid.SelectedItem is Product product)
        {
            _editingProductId = product.Id;
            ProductSkuTextBox.Text = product.Sku;
            ProductNameTextBox.Text = product.Name;
            ProductDescriptionTextBox.Text = product.Description;
            ProductPriceTextBox.Text = product.UnitPrice.ToString(CultureInfo.InvariantCulture);
        }
    }

    private async void SaveInvoiceButton_Click(object sender, RoutedEventArgs e)
    {
        if (InvoiceClientComboBox.SelectedValue is not int clientId || clientId == 0)
        {
            MessageBox.Show("Selectionnez un client.");
            return;
        }

        if (!InvoiceDetails.Any())
        {
            MessageBox.Show("Ajoutez au moins un detail.");
            return;
        }

        var invoice = new Invoice
        {
            Id = _editingInvoiceId,
            ClientId = clientId,
            Number = InvoiceNumberTextBox.Text,
            IssueDate = InvoiceIssueDatePicker.SelectedDate ?? DateTime.Today,
            DueDate = InvoiceDueDatePicker.SelectedDate ?? DateTime.Today.AddDays(30),
            Status = InvoiceStatusTextBox.Text,
            Notes = InvoiceNotesTextBox.Text
        };

        await _repository.SaveInvoiceAsync(invoice, InvoiceDetails.ToList());
        await LoadInvoicesAsync();
        ResetInvoiceForm();
        await UpdateSummaryAsync();
    }

    private async void DeleteInvoiceButton_Click(object sender, RoutedEventArgs e)
    {
        if (_editingInvoiceId == 0)
        {
            return;
        }

        await _repository.DeleteInvoiceAsync(_editingInvoiceId);
        await LoadInvoicesAsync();
        ResetInvoiceForm();
        await UpdateSummaryAsync();
    }

    private void ResetInvoiceButton_Click(object sender, RoutedEventArgs e) => ResetInvoiceForm();

    private void ResetInvoiceForm()
    {
        _editingInvoiceId = 0;
        InvoiceClientComboBox.SelectedIndex = Clients.Any() ? 0 : -1;
        InvoiceNumberTextBox.Text = $"FAC-{DateTime.UtcNow:yyyyMMdd}-001";
        InvoiceIssueDatePicker.SelectedDate = DateTime.Today;
        InvoiceDueDatePicker.SelectedDate = DateTime.Today.AddDays(30);
        InvoiceStatusTextBox.Text = "Brouillon";
        InvoiceNotesTextBox.Text = string.Empty;
        InvoiceDetails.Clear();
        InvoicesGrid.UnselectAll();
    }

    private async void InvoicesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (InvoicesGrid.SelectedItem is not Invoice invoice)
        {
            return;
        }

        _editingInvoiceId = invoice.Id;
        InvoiceClientComboBox.SelectedValue = invoice.ClientId;
        InvoiceNumberTextBox.Text = invoice.Number;
        InvoiceIssueDatePicker.SelectedDate = invoice.IssueDate;
        InvoiceDueDatePicker.SelectedDate = invoice.DueDate;
        InvoiceStatusTextBox.Text = invoice.Status;
        InvoiceNotesTextBox.Text = invoice.Notes;

        var details = await _repository.GetInvoiceDetailsAsync(invoice.Id);
        InvoiceDetails.Clear();
        foreach (var detail in details)
        {
            InvoiceDetails.Add(detail);
        }
    }

    private void AddDetailButton_Click(object sender, RoutedEventArgs e)
    {
        if (DetailProductComboBox.SelectedValue is not int productId || productId == 0)
        {
            MessageBox.Show("Selectionnez un produit.");
            return;
        }

        if (!int.TryParse(DetailQuantityTextBox.Text, out var quantity) || quantity <= 0)
        {
            MessageBox.Show("Quantite invalide.");
            return;
        }

        if (!decimal.TryParse(DetailDiscountTextBox.Text, CultureInfo.InvariantCulture, out var discount))
        {
            discount = 0m;
        }

        var product = Products.FirstOrDefault(p => p.Id == productId);
        if (product == null)
        {
            return;
        }

        InvoiceDetails.Add(new InvoiceDetail
        {
            ProductId = product.Id,
            Quantity = quantity,
            UnitPrice = product.UnitPrice,
            Discount = discount
        });

        DetailQuantityTextBox.Text = "1";
        DetailDiscountTextBox.Text = "0";
    }

    private void RemoveDetailButton_Click(object sender, RoutedEventArgs e)
    {
        if (InvoiceDetailsGrid.SelectedItem is InvoiceDetail detail)
        {
            InvoiceDetails.Remove(detail);
        }
    }
}
