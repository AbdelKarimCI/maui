using BillingSuite.Domain.Abstractions;
using BillingSuite.Domain.Repositories;
using BillingSuite.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IBillingRepository, InMemoryBillingRepository>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

var api = app.MapGroup("/api");

MapClientEndpoints(api);
MapProductEndpoints(api);
MapInvoiceEndpoints(api);

app.Run();

static void MapClientEndpoints(RouteGroupBuilder api)
{
    api.MapGet("/clients", async (string? search, IBillingRepository repository) =>
    {
        var clients = await repository.GetClientsAsync(search);
        return Results.Ok(clients);
    })
    .WithName("GetClients")
    .WithOpenApi();

    api.MapGet("/clients/{id:int}", async (int id, IBillingRepository repository) =>
    {
        var client = await repository.GetClientAsync(id);
        return client is null ? Results.NotFound() : Results.Ok(client);
    })
    .WithName("GetClientById")
    .WithOpenApi();

    api.MapPost("/clients", async (Client client, IBillingRepository repository) =>
    {
        var created = await repository.SaveClientAsync(client);
        return Results.Created($"/api/clients/{created.Id}", created);
    })
    .WithName("CreateClient")
    .WithOpenApi();

    api.MapPut("/clients/{id:int}", async (int id, Client client, IBillingRepository repository) =>
    {
        client.Id = id;
        var updated = await repository.SaveClientAsync(client);
        return Results.Ok(updated);
    })
    .WithName("UpdateClient")
    .WithOpenApi();

    api.MapDelete("/clients/{id:int}", async (int id, IBillingRepository repository) =>
    {
        await repository.DeleteClientAsync(id);
        return Results.NoContent();
    })
    .WithName("DeleteClient")
    .WithOpenApi();
}

static void MapProductEndpoints(RouteGroupBuilder api)
{
    api.MapGet("/products", async (string? search, IBillingRepository repository) =>
    {
        var products = await repository.GetProductsAsync(search);
        return Results.Ok(products);
    })
    .WithName("GetProducts")
    .WithOpenApi();

    api.MapGet("/products/{id:int}", async (int id, IBillingRepository repository) =>
    {
        var product = await repository.GetProductAsync(id);
        return product is null ? Results.NotFound() : Results.Ok(product);
    })
    .WithName("GetProductById")
    .WithOpenApi();

    api.MapPost("/products", async (Product product, IBillingRepository repository) =>
    {
        var created = await repository.SaveProductAsync(product);
        return Results.Created($"/api/products/{created.Id}", created);
    })
    .WithName("CreateProduct")
    .WithOpenApi();

    api.MapPut("/products/{id:int}", async (int id, Product product, IBillingRepository repository) =>
    {
        product.Id = id;
        var updated = await repository.SaveProductAsync(product);
        return Results.Ok(updated);
    })
    .WithName("UpdateProduct")
    .WithOpenApi();

    api.MapDelete("/products/{id:int}", async (int id, IBillingRepository repository) =>
    {
        await repository.DeleteProductAsync(id);
        return Results.NoContent();
    })
    .WithName("DeleteProduct")
    .WithOpenApi();
}

static void MapInvoiceEndpoints(RouteGroupBuilder api)
{
    api.MapGet("/invoices", async (bool includeDetails, IBillingRepository repository) =>
    {
        var invoices = await repository.GetInvoicesAsync(includeDetails);
        return Results.Ok(invoices);
    })
    .WithName("GetInvoices")
    .WithOpenApi();

    api.MapGet("/invoices/{id:int}", async (int id, bool includeDetails, IBillingRepository repository) =>
    {
        var invoice = await repository.GetInvoiceAsync(id, includeDetails);
        return invoice is null ? Results.NotFound() : Results.Ok(invoice);
    })
    .WithName("GetInvoiceById")
    .WithOpenApi();

    api.MapGet("/invoices/{id:int}/details", async (int id, IBillingRepository repository) =>
    {
        var details = await repository.GetInvoiceDetailsAsync(id);
        return Results.Ok(details);
    })
    .WithName("GetInvoiceDetails")
    .WithOpenApi();

    api.MapPost("/invoices", async (InvoiceDocument payload, IBillingRepository repository) =>
    {
        var created = await repository.SaveInvoiceAsync(payload.Invoice, payload.Details);
        return Results.Created($"/api/invoices/{created.Id}", created);
    })
    .WithName("CreateInvoice")
    .WithOpenApi();

    api.MapPut("/invoices/{id:int}", async (int id, InvoiceDocument payload, IBillingRepository repository) =>
    {
        payload.Invoice.Id = id;
        var updated = await repository.SaveInvoiceAsync(payload.Invoice, payload.Details);
        return Results.Ok(updated);
    })
    .WithName("UpdateInvoice")
    .WithOpenApi();

    api.MapDelete("/invoices/{id:int}", async (int id, IBillingRepository repository) =>
    {
        await repository.DeleteInvoiceAsync(id);
        return Results.NoContent();
    })
    .WithName("DeleteInvoice")
    .WithOpenApi();
}

internal sealed record InvoiceDocument(Invoice Invoice, IReadOnlyList<InvoiceDetail> Details);
