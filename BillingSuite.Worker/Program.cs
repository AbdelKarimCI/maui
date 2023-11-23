using BillingSuite.Domain.Abstractions;
using BillingSuite.Domain.Repositories;
using BillingSuite.Worker;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton<IBillingRepository>(_ => new InMemoryBillingRepository());
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddHostedService<InvoiceReminderWorker>();

var host = builder.Build();
await host.RunAsync();
