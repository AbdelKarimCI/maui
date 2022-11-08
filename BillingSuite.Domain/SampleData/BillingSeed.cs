using BillingSuite.Models;

namespace BillingSuite.Domain.SampleData;

/// <summary>
/// Fournit un jeu de données de démonstration cohérent pour la suite BillingSuite.
/// Conçu pour illustrer les scénarios CRUD sur les clients, produits et factures.
/// </summary>
public static class BillingSeed
{
    public static IReadOnlyList<Client> Clients => new[]
    {
        new Client
        {
            FullName = "Jean Dupont",
            Email = "jean.dupont@example.com",
            Phone = "+33 1 55 22 11 00",
            Address = "10 Rue de la Paix, Paris"
        },
        new Client
        {
            FullName = "Sophie Martin",
            Email = "sophie.martin@example.com",
            Phone = "+33 4 72 33 44 55",
            Address = "12 Avenue des Alpes, Lyon"
        },
        new Client
        {
            FullName = "Karim Benali",
            Email = "karim.benali@example.com",
            Phone = "+33 5 61 44 55 66",
            Address = "5 Rue du Soleil, Toulouse"
        }
    };

    public static IReadOnlyList<Product> Products => new[]
    {
        new Product
        {
            Sku = "SRV-001",
            Name = "Consultation strategique",
            Description = "Session de conseil de 2 heures",
            UnitPrice = 250m
        },
        new Product
        {
            Sku = "DEV-001",
            Name = "Développement fonctionnalité",
            Description = "Implementation de fonctionnalite sur mesure",
            UnitPrice = 600m
        },
        new Product
        {
            Sku = "SUP-001",
            Name = "Support premium",
            Description = "Support annuel 7/7",
            UnitPrice = 1200m
        },
        new Product
        {
            Sku = "HOS-001",
            Name = "Hebergement cloud",
            Description = "Instance dediee avec supervision",
            UnitPrice = 450m
        }
    };

    public static Invoice BuildSampleInvoice(DateTime? issueDate = null)
    {
        var invoiceDate = issueDate ?? DateTime.Today.AddDays(-7);
        return new Invoice
        {
            Number = $"FAC-{invoiceDate:yyyyMMdd}-001",
            IssueDate = invoiceDate,
            DueDate = invoiceDate.AddDays(30),
            Status = "Envoyee",
            Notes = "Merci pour votre collaboration continue."
        };
    }

    public static IReadOnlyList<InvoiceDetail> BuildInvoiceDetails(Invoice invoice, IReadOnlyList<Product> products)
    {
        if (products.Count < 2)
        {
            throw new ArgumentException("Au moins deux produits sont requis pour generer une facture d'exemple.", nameof(products));
        }

        return new[]
        {
            new InvoiceDetail
            {
                InvoiceId = invoice.Id,
                ProductId = products[0].Id,
                Quantity = 1,
                UnitPrice = products[0].UnitPrice
            },
            new InvoiceDetail
            {
                InvoiceId = invoice.Id,
                ProductId = products[1].Id,
                Quantity = 2,
                UnitPrice = products[1].UnitPrice,
                Discount = 50m
            }
        };
    }
}
