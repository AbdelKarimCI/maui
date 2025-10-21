using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using BillingSuite.Domain.Abstractions;
using BillingSuite.Domain.Repositories;
using BillingSuite.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IBillingRepository, InMemoryBillingRepository>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler();
builder.Services.AddOutputCache(options =>
{
    options.AddBasePolicy(policy => policy.Expire(TimeSpan.FromSeconds(30)));
});
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("api", configure =>
    {
        configure.PermitLimit = 100;
        configure.Window = TimeSpan.FromMinutes(1);
        configure.QueueLimit = 0;
    });
});
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseCors();
app.UseExceptionHandler();
app.UseRateLimiter();
app.UseOutputCache();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapHealthChecks("/health");

var api = app.MapGroup("/api")
    .RequireRateLimiting("api")
    .WithOpenApi();

MapClientEndpoints(api);
MapProductEndpoints(api);
MapInvoiceEndpoints(api);
MapDashboardEndpoints(api);

app.Run();

static void MapClientEndpoints(RouteGroupBuilder api)
{
    var clients = api.MapGroup("/clients");

    clients.MapGet("/", async Task<Ok<IReadOnlyList<Client>>> (string? search, IBillingRepository repository) =>
    {
        var result = await repository.GetClientsAsync(search);
        return TypedResults.Ok(result);
    })
    .WithName("GetClients")
    .CacheOutput(policy => policy.Tag("clients").SetVaryByQuery("search"));

    clients.MapGet("/{id:int}", async Task<Results<Ok<Client>, NotFound>> (int id, IBillingRepository repository) =>
    {
        var client = await repository.GetClientAsync(id);
        return client is null ? TypedResults.NotFound() : TypedResults.Ok(client);
    })
    .WithName("GetClient")
    .CacheOutput(policy => policy.Tag("clients").SetVaryByRouteValue("id"));

    clients.MapPost("/", async Task<CreatedAtRoute<Client>> (Client client, IBillingRepository repository, IOutputCacheStore cache, HttpContext context) =>
    {
        var created = await repository.SaveClientAsync(client);
        await cache.EvictByTagAsync("clients", context.RequestAborted);
        await cache.EvictByTagAsync("invoices", context.RequestAborted);
        await cache.EvictByTagAsync("dashboard", context.RequestAborted);
        return TypedResults.CreatedAtRoute(created, "GetClient", new { id = created.Id });
    })
    .WithName("CreateClient");

    clients.MapPut("/{id:int}", async Task<Results<Ok<Client>, NotFound>> (int id, Client client, IBillingRepository repository, IOutputCacheStore cache, HttpContext context) =>
    {
        var existing = await repository.GetClientAsync(id);
        if (existing is null)
        {
            return TypedResults.NotFound();
        }

        client.Id = id;
        var updated = await repository.SaveClientAsync(client);
        await cache.EvictByTagAsync("clients", context.RequestAborted);
        await cache.EvictByTagAsync("invoices", context.RequestAborted);
        await cache.EvictByTagAsync("dashboard", context.RequestAborted);
        return TypedResults.Ok(updated);
    })
    .WithName("UpdateClient");

    clients.MapDelete("/{id:int}", async Task<Results<NoContent, NotFound>> (int id, IBillingRepository repository, IOutputCacheStore cache, HttpContext context) =>
    {
        var existing = await repository.GetClientAsync(id);
        if (existing is null)
        {
            return TypedResults.NotFound();
        }

        await repository.DeleteClientAsync(id);
        await cache.EvictByTagAsync("clients", context.RequestAborted);
        await cache.EvictByTagAsync("invoices", context.RequestAborted);
        await cache.EvictByTagAsync("dashboard", context.RequestAborted);
        return TypedResults.NoContent();
    })
    .WithName("DeleteClient");
}

static void MapProductEndpoints(RouteGroupBuilder api)
{
    var products = api.MapGroup("/products");

    products.MapGet("/", async Task<Ok<IReadOnlyList<Product>>> (string? search, IBillingRepository repository) =>
    {
        var result = await repository.GetProductsAsync(search);
        return TypedResults.Ok(result);
    })
    .WithName("GetProducts")
    .CacheOutput(policy => policy.Tag("products").SetVaryByQuery("search"));

    products.MapGet("/{id:int}", async Task<Results<Ok<Product>, NotFound>> (int id, IBillingRepository repository) =>
    {
        var product = await repository.GetProductAsync(id);
        return product is null ? TypedResults.NotFound() : TypedResults.Ok(product);
    })
    .WithName("GetProduct")
    .CacheOutput(policy => policy.Tag("products").SetVaryByRouteValue("id"));

    products.MapPost("/", async Task<CreatedAtRoute<Product>> (Product product, IBillingRepository repository, IOutputCacheStore cache, HttpContext context) =>
    {
        var created = await repository.SaveProductAsync(product);
        await cache.EvictByTagAsync("products", context.RequestAborted);
        await cache.EvictByTagAsync("invoices", context.RequestAborted);
        await cache.EvictByTagAsync("invoice-details", context.RequestAborted);
        await cache.EvictByTagAsync("dashboard", context.RequestAborted);
        return TypedResults.CreatedAtRoute(created, "GetProduct", new { id = created.Id });
    })
    .WithName("CreateProduct");

    products.MapPut("/{id:int}", async Task<Results<Ok<Product>, NotFound>> (int id, Product product, IBillingRepository repository, IOutputCacheStore cache, HttpContext context) =>
    {
        var existing = await repository.GetProductAsync(id);
        if (existing is null)
        {
            return TypedResults.NotFound();
        }

        product.Id = id;
        var updated = await repository.SaveProductAsync(product);
        await cache.EvictByTagAsync("products", context.RequestAborted);
        await cache.EvictByTagAsync("invoices", context.RequestAborted);
        await cache.EvictByTagAsync("invoice-details", context.RequestAborted);
        await cache.EvictByTagAsync("dashboard", context.RequestAborted);
        return TypedResults.Ok(updated);
    })
    .WithName("UpdateProduct");

    products.MapDelete("/{id:int}", async Task<Results<NoContent, NotFound>> (int id, IBillingRepository repository, IOutputCacheStore cache, HttpContext context) =>
    {
        var existing = await repository.GetProductAsync(id);
        if (existing is null)
        {
            return TypedResults.NotFound();
        }

        await repository.DeleteProductAsync(id);
        await cache.EvictByTagAsync("products", context.RequestAborted);
        await cache.EvictByTagAsync("invoices", context.RequestAborted);
        await cache.EvictByTagAsync("invoice-details", context.RequestAborted);
        await cache.EvictByTagAsync("dashboard", context.RequestAborted);
        return TypedResults.NoContent();
    })
    .WithName("DeleteProduct");
}

static void MapInvoiceEndpoints(RouteGroupBuilder api)
{
    var invoices = api.MapGroup("/invoices");

    invoices.MapGet("/", async Task<Ok<IReadOnlyList<Invoice>>> (bool includeDetails, IBillingRepository repository) =>
    {
        var result = await repository.GetInvoicesAsync(includeDetails);
        return TypedResults.Ok(result);
    })
    .WithName("GetInvoices")
    .CacheOutput(policy => policy.Tag("invoices").SetVaryByQuery("includeDetails"));

    invoices.MapGet("/{id:int}", async Task<Results<Ok<Invoice>, NotFound>> (int id, bool includeDetails, IBillingRepository repository) =>
    {
        var invoice = await repository.GetInvoiceAsync(id, includeDetails);
        return invoice is null ? TypedResults.NotFound() : TypedResults.Ok(invoice);
    })
    .WithName("GetInvoice")
    .CacheOutput(policy => policy.Tag("invoices").SetVaryByRouteValue("id").SetVaryByQuery("includeDetails"));

    invoices.MapPost("/", async Task<Results<CreatedAtRoute<Invoice>, ValidationProblem>> (InvoiceDocument payload, IBillingRepository repository, IOutputCacheStore cache, HttpContext context) =>
    {
        if (payload.Details is not { Count: > 0 })
        {
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                ["details"] = new[] { "La facture doit contenir au moins une ligne de detail." }
            });
        }

        var created = await repository.SaveInvoiceAsync(payload.Invoice, payload.Details);
        await cache.EvictByTagAsync("invoices", context.RequestAborted);
        await cache.EvictByTagAsync("invoice-details", context.RequestAborted);
        await cache.EvictByTagAsync("dashboard", context.RequestAborted);
        return TypedResults.CreatedAtRoute(created, "GetInvoice", new { id = created.Id });
    })
    .WithName("CreateInvoice");

    invoices.MapPut("/{id:int}", async Task<Results<Ok<Invoice>, NotFound, ValidationProblem>> (int id, InvoiceDocument payload, IBillingRepository repository, IOutputCacheStore cache, HttpContext context) =>
    {
        if (payload.Details is not { Count: > 0 })
        {
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                ["details"] = new[] { "La facture doit contenir au moins une ligne de detail." }
            });
        }

        var existing = await repository.GetInvoiceAsync(id, includeDetails: false);
        if (existing is null)
        {
            return TypedResults.NotFound();
        }

        payload.Invoice.Id = id;
        var updated = await repository.SaveInvoiceAsync(payload.Invoice, payload.Details);
        await cache.EvictByTagAsync("invoices", context.RequestAborted);
        await cache.EvictByTagAsync("invoice-details", context.RequestAborted);
        await cache.EvictByTagAsync("dashboard", context.RequestAborted);
        return TypedResults.Ok(updated);
    })
    .WithName("UpdateInvoice");

    invoices.MapDelete("/{id:int}", async Task<Results<NoContent, NotFound>> (int id, IBillingRepository repository, IOutputCacheStore cache, HttpContext context) =>
    {
        var existing = await repository.GetInvoiceAsync(id, includeDetails: false);
        if (existing is null)
        {
            return TypedResults.NotFound();
        }

        await repository.DeleteInvoiceAsync(id);
        await cache.EvictByTagAsync("invoices", context.RequestAborted);
        await cache.EvictByTagAsync("invoice-details", context.RequestAborted);
        await cache.EvictByTagAsync("dashboard", context.RequestAborted);
        return TypedResults.NoContent();
    })
    .WithName("DeleteInvoice");

    var details = invoices.MapGroup("/{invoiceId:int}/details");

    details.MapGet("/", async Task<Results<Ok<IReadOnlyList<InvoiceDetail>>, NotFound>> (int invoiceId, IBillingRepository repository) =>
    {
        var invoice = await repository.GetInvoiceAsync(invoiceId, includeDetails: false);
        if (invoice is null)
        {
            return TypedResults.NotFound();
        }

        var items = await repository.GetInvoiceDetailsAsync(invoiceId);
        return TypedResults.Ok(items);
    })
    .WithName("GetInvoiceDetails")
    .CacheOutput(policy => policy.Tag("invoice-details").SetVaryByRouteValue("invoiceId"));

    details.MapGet("/{detailId:int}", async Task<Results<Ok<InvoiceDetail>, NotFound>> (int invoiceId, int detailId, IBillingRepository repository) =>
    {
        var detail = await repository.GetInvoiceDetailAsync(invoiceId, detailId);
        return detail is null ? TypedResults.NotFound() : TypedResults.Ok(detail);
    })
    .WithName("GetInvoiceDetail")
    .CacheOutput(policy => policy.Tag("invoice-details").SetVaryByRouteValue("invoiceId").SetVaryByRouteValue("detailId"));

    details.MapPost("/", async Task<Results<CreatedAtRoute<InvoiceDetail>, NotFound, ValidationProblem>> (int invoiceId, InvoiceDetail detail, IBillingRepository repository, IOutputCacheStore cache, HttpContext context) =>
    {
        if (detail.ProductId == 0 || detail.Quantity <= 0)
        {
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                ["detail"] = new[] { "Le produit et la quantite doivent etre renseignes." }
            });
        }

        var invoice = await repository.GetInvoiceAsync(invoiceId, includeDetails: false);
        if (invoice is null)
        {
            return TypedResults.NotFound();
        }

        var created = await repository.SaveInvoiceDetailAsync(invoiceId, detail);
        await cache.EvictByTagAsync("invoices", context.RequestAborted);
        await cache.EvictByTagAsync("invoice-details", context.RequestAborted);
        await cache.EvictByTagAsync("dashboard", context.RequestAborted);
        return TypedResults.CreatedAtRoute(created, "GetInvoiceDetail", new { invoiceId, detailId = created.Id });
    })
    .WithName("CreateInvoiceDetail");

    details.MapPut("/{detailId:int}", async Task<Results<Ok<InvoiceDetail>, NotFound, ValidationProblem>> (int invoiceId, int detailId, InvoiceDetail detail, IBillingRepository repository, IOutputCacheStore cache, HttpContext context) =>
    {
        if (detail.ProductId == 0 || detail.Quantity <= 0)
        {
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                ["detail"] = new[] { "Le produit et la quantite doivent etre renseignes." }
            });
        }

        var existing = await repository.GetInvoiceDetailAsync(invoiceId, detailId);
        if (existing is null)
        {
            return TypedResults.NotFound();
        }

        detail.Id = detailId;
        var updated = await repository.SaveInvoiceDetailAsync(invoiceId, detail);
        await cache.EvictByTagAsync("invoices", context.RequestAborted);
        await cache.EvictByTagAsync("invoice-details", context.RequestAborted);
        await cache.EvictByTagAsync("dashboard", context.RequestAborted);
        return TypedResults.Ok(updated);
    })
    .WithName("UpdateInvoiceDetail");

    details.MapDelete("/{detailId:int}", async Task<Results<NoContent, NotFound>> (int invoiceId, int detailId, IBillingRepository repository, IOutputCacheStore cache, HttpContext context) =>
    {
        var existing = await repository.GetInvoiceDetailAsync(invoiceId, detailId);
        if (existing is null)
        {
            return TypedResults.NotFound();
        }

        await repository.DeleteInvoiceDetailAsync(invoiceId, detailId);
        await cache.EvictByTagAsync("invoices", context.RequestAborted);
        await cache.EvictByTagAsync("invoice-details", context.RequestAborted);
        await cache.EvictByTagAsync("dashboard", context.RequestAborted);
        return TypedResults.NoContent();
    })
    .WithName("DeleteInvoiceDetail");
}

static void MapDashboardEndpoints(RouteGroupBuilder api)
{
    api.MapGet("/dashboard", async Task<Ok<BillingSummary>> (IBillingRepository repository) =>
    {
        var summary = await repository.GetSummaryAsync();
        return TypedResults.Ok(summary);
    })
    .WithName("GetDashboard")
    .CacheOutput(policy => policy.Tag("dashboard"));
}

internal sealed record InvoiceDocument(
    [property: Required] Invoice Invoice,
    [property: Required, MinLength(1)] IReadOnlyList<InvoiceDetail> Details);



