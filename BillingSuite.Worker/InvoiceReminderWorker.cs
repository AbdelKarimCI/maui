using BillingSuite.Domain.Abstractions;
using BillingSuite.Models;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Threading;

namespace BillingSuite.Worker;

/// <summary>
/// Service d'arriere-plan charge de detecter les factures arrivant a echeance
/// et de simuler l'envoi de notifications.
/// </summary>
public sealed class InvoiceReminderWorker(
    ILogger<InvoiceReminderWorker> logger,
    IBillingRepository repository,
    TimeProvider timeProvider) : BackgroundService
{
    private static readonly TimeSpan PollingInterval = TimeSpan.FromMinutes(1);
    private const int ReminderWindowInDays = 7;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("InvoiceReminderWorker demarre a {Timestamp}", timeProvider.GetLocalNow());

        await using var timer = new PeriodicTimer(PollingInterval, timeProvider);
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await ProcessPendingInvoicesAsync(stoppingToken);
        }
    }

    private async Task ProcessPendingInvoicesAsync(CancellationToken cancellationToken)
    {
        var now = timeProvider.GetLocalNow().DateTime;
        var upcomingDueDate = now.Date.AddDays(ReminderWindowInDays);

        var invoices = await repository.GetInvoicesAsync(includeDetails: true, cancellationToken);
        var candidates = invoices
            .Where(invoice => invoice.DueDate.Date <= upcomingDueDate && invoice.DueDate.Date >= now.Date)
            .OrderBy(invoice => invoice.DueDate)
            .ToList();

        var summary = await repository.GetSummaryAsync(cancellationToken);
        logger.LogInformation(
            "Etat global: {ClientCount} clients, {InvoiceCount} factures, total facture {TotalInvoiced}, encours {OutstandingBalance}.",
            summary.ClientCount,
            summary.InvoiceCount,
            summary.TotalInvoiced,
            summary.OutstandingBalance);

        if (candidates.Count == 0)
        {
            logger.LogDebug("Aucune facture a rappeler pour la periode se terminant le {DueDate:d}.", upcomingDueDate);
            return;
        }

        logger.LogInformation("Detection de {Count} facture(s) a rappeler avant le {DueDate:d}.", candidates.Count, upcomingDueDate);

        foreach (var invoice in candidates)
        {
            NotifyInvoice(invoice);
        }
    }

    private void NotifyInvoice(Invoice invoice)
    {
        logger.LogInformation(
            "Rappel facture {Number} pour le client #{ClientId} - echeance {DueDate:d} - montant {Total:C}",
            invoice.Number,
            invoice.ClientId,
            invoice.DueDate,
            invoice.TotalAmount);
    }
}
