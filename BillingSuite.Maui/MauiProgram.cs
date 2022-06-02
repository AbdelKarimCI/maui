using BillingSuite.Helpers;
using BillingSuite.Repositories;
using BillingSuite.Services;
using BillingSuite.ViewModels;
using CommunityToolkit.Maui;

namespace BillingSuite;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                // Keep default system fonts to avoid embedding binaries in the repository.
            });

        builder.Services.AddSingleton<DatabaseService>();
        builder.Services.AddSingleton<ClientRepository>();
        builder.Services.AddSingleton<ProductRepository>();
        builder.Services.AddSingleton<InvoiceRepository>();
        builder.Services.AddSingleton<InvoiceDetailRepository>();

        builder.Services.AddTransient<DashboardViewModel>();
        builder.Services.AddTransient<ClientsViewModel>();
        builder.Services.AddTransient<ClientEditorViewModel>();
        builder.Services.AddTransient<ProductsViewModel>();
        builder.Services.AddTransient<ProductEditorViewModel>();
        builder.Services.AddTransient<InvoicesViewModel>();
        builder.Services.AddTransient<InvoiceEditorViewModel>();

        var app = builder.Build();
        ServiceHelper.Initialize(app.Services);
        return app;
    }
}
