namespace BillingSuite.Helpers;

public static class ServiceHelper
{
    private static IServiceProvider? _serviceProvider;

    public static void Initialize(IServiceProvider provider) =>
        _serviceProvider = provider ?? throw new ArgumentNullException(nameof(provider));

    public static TService GetService<TService>() where TService : notnull =>
        Current.GetService<TService>() ?? throw new InvalidOperationException($"Service {typeof(TService)} introuvable.");

    public static IServiceProvider Current =>
        _serviceProvider ?? Application.Current?.Handler?.MauiContext?.Services
        ?? throw new InvalidOperationException("Les services MAUI ne sont pas encore disponibles.");
}
