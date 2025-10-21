using System.Globalization;
using BillingSuite.Domain.Abstractions;
using BillingSuite.Domain.Repositories;
using BillingSuite.Models;

var repository = new InMemoryBillingRepository();
await RunAsync(repository);

static async Task RunAsync(IBillingRepository repository)
{
    Console.OutputEncoding = System.Text.Encoding.UTF8;

    while (true)
    {
        Console.WriteLine("=== BillingSuite Console ===");
        Console.WriteLine("1. Clients");
        Console.WriteLine("2. Products");
        Console.WriteLine("3. Invoices");
        Console.WriteLine("4. Dashboard");
        Console.WriteLine("0. Exit");
        Console.Write("Select menu: ");
        var choice = Console.ReadLine();
        Console.WriteLine();

        switch (choice)
        {
            case "1":
                await ManageClientsAsync(repository);
                break;
            case "2":
                await ManageProductsAsync(repository);
                break;
            case "3":
                await ManageInvoicesAsync(repository);
                break;
            case "4":
                await ShowDashboardAsync(repository);
                break;
            case "0":
                Console.WriteLine("Good bye!");
                return;
            default:
                Console.WriteLine("Unknown option.");
                break;
        }

        Console.WriteLine();
    }
}

static async Task ManageClientsAsync(IBillingRepository repository)
{
    while (true)
    {
        Console.WriteLine("--- Clients ---");
        var clients = await repository.GetClientsAsync();
        foreach (var client in clients)
        {
            Console.WriteLine($"{client.Id,3} | {client.FullName,-30} | {client.Email}");
        }

        Console.WriteLine("A) Add   E) Edit   D) Delete   R) Return");
        Console.Write("Choice: ");
        var choice = Console.ReadLine()?.Trim().ToUpperInvariant();
        Console.WriteLine();

        switch (choice)
        {
            case "A":
                var newClient = new Client
                {
                    FullName = Prompt("Full name: "),
                    Email = Prompt("Email: "),
                    Phone = Prompt("Phone: "),
                    Address = Prompt("Address: ")
                };
                await repository.SaveClientAsync(newClient);
                break;
            case "E":
                if (!int.TryParse(Prompt("Client id: "), out var editId))
                {
                    Console.WriteLine("Invalid id.");
                    break;
                }

                var existing = await repository.GetClientAsync(editId);
                if (existing == null)
                {
                    Console.WriteLine("Client not found.");
                    break;
                }

                existing.FullName = Prompt($"Full name ({existing.FullName}): ", existing.FullName);
                existing.Email = Prompt($"Email ({existing.Email}): ", existing.Email);
                existing.Phone = Prompt($"Phone ({existing.Phone}): ", existing.Phone);
                existing.Address = Prompt($"Address ({existing.Address}): ", existing.Address);
                await repository.SaveClientAsync(existing);
                break;
            case "D":
                if (int.TryParse(Prompt("Client id: "), out var deleteId))
                {
                    await repository.DeleteClientAsync(deleteId);
                }
                else
                {
                    Console.WriteLine("Invalid id.");
                }
                break;
            case "R":
                return;
            default:
                Console.WriteLine("Unknown option.");
                break;
        }

        Console.WriteLine();
    }
}

static async Task ManageProductsAsync(IBillingRepository repository)
{
    while (true)
    {
        Console.WriteLine("--- Products ---");
        var products = await repository.GetProductsAsync();
        foreach (var product in products)
        {
            Console.WriteLine($"{product.Id,3} | {product.Sku,-10} | {product.Name,-25} | {product.UnitPrice,8:C}");
        }

        Console.WriteLine("A) Add   E) Edit   D) Delete   R) Return");
        Console.Write("Choice: ");
        var choice = Console.ReadLine()?.Trim().ToUpperInvariant();
        Console.WriteLine();

        switch (choice)
        {
            case "A":
                var newProduct = new Product
                {
                    Sku = Prompt("SKU: "),
                    Name = Prompt("Name: "),
                    Description = Prompt("Description: "),
                    UnitPrice = decimal.TryParse(Prompt("Unit price: "), out var price) ? price : 0m
                };
                await repository.SaveProductAsync(newProduct);
                break;
            case "E":
                if (!int.TryParse(Prompt("Product id: "), out var editId))
                {
                    Console.WriteLine("Invalid id.");
                    break;
                }

                var existing = await repository.GetProductAsync(editId);
                if (existing == null)
                {
                    Console.WriteLine("Product not found.");
                    break;
                }

                existing.Sku = Prompt($"SKU ({existing.Sku}): ", existing.Sku);
                existing.Name = Prompt($"Name ({existing.Name}): ", existing.Name);
                existing.Description = Prompt($"Description ({existing.Description}): ", existing.Description);
                existing.UnitPrice = decimal.TryParse(Prompt($"Unit price ({existing.UnitPrice}): ", existing.UnitPrice.ToString()), out var updatedPrice)
                    ? updatedPrice
                    : existing.UnitPrice;
                await repository.SaveProductAsync(existing);
                break;
            case "D":
                if (int.TryParse(Prompt("Product id: "), out var deleteId))
                {
                    await repository.DeleteProductAsync(deleteId);
                }
                else
                {
                    Console.WriteLine("Invalid id.");
                }
                break;
            case "R":
                return;
            default:
                Console.WriteLine("Unknown option.");
                break;
        }

        Console.WriteLine();
    }
}

static async Task ManageInvoicesAsync(IBillingRepository repository)
{
    while (true)
    {
        Console.WriteLine("--- Invoices ---");
        var invoices = await repository.GetInvoicesAsync();
        foreach (var invoice in invoices)
        {
            Console.WriteLine($"{invoice.Id,3} | {invoice.Number,-15} | Client #{invoice.ClientId,-5} | {invoice.IssueDate:d} | {invoice.TotalAmount,8:C} | {invoice.Status}");
        }

        Console.WriteLine("A) Add   E) Edit   D) Delete   R) Return");
        Console.Write("Choice: ");
        var choice = Console.ReadLine()?.Trim().ToUpperInvariant();
        Console.WriteLine();

        switch (choice)
        {
            case "A":
                await CreateInvoiceAsync(repository);
                break;
            case "E":
                if (int.TryParse(Prompt("Invoice id: "), out var editId))
                {
                    await CreateInvoiceAsync(repository, editId);
                }
                else
                {
                    Console.WriteLine("Invalid id.");
                }
                break;
            case "D":
                if (int.TryParse(Prompt("Invoice id: "), out var deleteId))
                {
                    await repository.DeleteInvoiceAsync(deleteId);
                }
                else
                {
                    Console.WriteLine("Invalid id.");
                }
                break;
            case "R":
                return;
            default:
                Console.WriteLine("Unknown option.");
                break;
        }

        Console.WriteLine();
    }
}

static async Task ShowDashboardAsync(IBillingRepository repository)
{
    var summary = await repository.GetSummaryAsync();

    Console.WriteLine("--- Dashboard ---");
    Console.WriteLine($"Clients: {summary.ClientCount}");
    Console.WriteLine($"Products: {summary.ProductCount}");
    Console.WriteLine($"Invoices: {summary.InvoiceCount} (Draft: {summary.DraftInvoices}, Sent: {summary.SentInvoices}, Paid: {summary.PaidInvoices}, Overdue: {summary.OverdueInvoices})");
    Console.WriteLine($"Total invoiced: {summary.TotalInvoiced.ToString("C", CultureInfo.CurrentCulture)}");
    Console.WriteLine($"Revenue this month: {summary.RevenueThisMonth.ToString("C", CultureInfo.CurrentCulture)}");
    Console.WriteLine($"Outstanding balance: {summary.OutstandingBalance.ToString("C", CultureInfo.CurrentCulture)}");
    Console.WriteLine($"Average invoice: {summary.AverageInvoiceValue.ToString("C", CultureInfo.CurrentCulture)}");
    Console.WriteLine($"Generated at (UTC): {summary.GeneratedAtUtc:yyyy-MM-dd HH:mm:ss}");
}

static async Task CreateInvoiceAsync(IBillingRepository repository, int invoiceId = 0)
{
    Invoice invoice;
    List<InvoiceDetail> details;

    if (invoiceId == 0)
    {
        invoice = new Invoice
        {
            ClientId = int.TryParse(Prompt("Client id: "), out var clientId) ? clientId : 0,
            Number = Prompt("Number: "),
            IssueDate = DateTime.TryParse(Prompt("Issue date (yyyy-MM-dd): "), out var issue) ? issue : DateTime.Today,
            DueDate = DateTime.TryParse(Prompt("Due date (yyyy-MM-dd): "), out var due) ? due : DateTime.Today.AddDays(30),
            Status = Prompt("Status: ", "Draft"),
            Notes = Prompt("Notes: ")
        };

        details = new List<InvoiceDetail>();
    }
    else
    {
        var existing = await repository.GetInvoiceAsync(invoiceId, includeDetails: true);
        if (existing == null)
        {
            Console.WriteLine("Invoice not found.");
            return;
        }

        invoice = existing;
        invoice.ClientId = int.TryParse(Prompt($"Client id ({existing.ClientId}): ", existing.ClientId.ToString()), out var clientId)
            ? clientId
            : existing.ClientId;
        invoice.Number = Prompt($"Number ({existing.Number}): ", existing.Number);
        invoice.IssueDate = DateTime.TryParse(Prompt($"Issue date ({existing.IssueDate:yyyy-MM-dd}): ", existing.IssueDate.ToString("yyyy-MM-dd")), out var issue)
            ? issue
            : existing.IssueDate;
        invoice.DueDate = DateTime.TryParse(Prompt($"Due date ({existing.DueDate:yyyy-MM-dd}): ", existing.DueDate.ToString("yyyy-MM-dd")), out var due)
            ? due
            : existing.DueDate;
        invoice.Status = Prompt($"Status ({existing.Status}): ", existing.Status);
        invoice.Notes = Prompt($"Notes ({existing.Notes}): ", existing.Notes);
        details = (await repository.GetInvoiceDetailsAsync(invoiceId)).Select(CloneDetail).ToList();
    }

    while (true)
    {
        Console.WriteLine("--- Line items ---");
        for (var index = 0; index < details.Count; index++)
        {
            var detail = details[index];
            Console.WriteLine($"{index + 1,2}. Product #{detail.ProductId} | Qty {detail.Quantity} | Unit {detail.UnitPrice:C} | Discount {detail.Discount:C}");
        }

        Console.WriteLine("A) Add line   R) Remove line   C) Continue");
        Console.Write("Choice: ");
        var choice = Console.ReadLine()?.Trim().ToUpperInvariant();

        switch (choice)
        {
            case "A":
                var productId = int.TryParse(Prompt("Product id: "), out var pid) ? pid : 0;
                var qty = int.TryParse(Prompt("Quantity: "), out var q) ? q : 1;
                var unit = decimal.TryParse(Prompt("Unit price: "), out var unitPrice) ? unitPrice : 0m;
                var discount = decimal.TryParse(Prompt("Discount: "), out var disc) ? disc : 0m;
                details.Add(new InvoiceDetail
                {
                    ProductId = productId,
                    Quantity = qty,
                    UnitPrice = unit,
                    Discount = disc
                });
                break;
            case "R":
                if (int.TryParse(Prompt("Line number: "), out var index))
                {
                    if (index > 0 && index <= details.Count)
                    {
                        details.RemoveAt(index - 1);
                    }
                }
                break;
            case "C":
                goto SaveInvoice;
            default:
                Console.WriteLine("Unknown option.");
                break;
        }
    }

SaveInvoice:
    if (!details.Any())
    {
        Console.WriteLine("Invoice must have at least one line.");
        return;
    }

    await repository.SaveInvoiceAsync(invoice, details);
}

static string Prompt(string message, string? defaultValue = null)
{
    Console.Write(message);
    var input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input))
    {
        return defaultValue ?? string.Empty;
    }

    return input;
}

static InvoiceDetail CloneDetail(InvoiceDetail detail) => new()
{
    Id = detail.Id,
    InvoiceId = detail.InvoiceId,
    ProductId = detail.ProductId,
    Quantity = detail.Quantity,
    UnitPrice = detail.UnitPrice,
    Discount = detail.Discount
};
