namespace BillingSuite;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(Pages.ClientEditorPage), typeof(Pages.ClientEditorPage));
        Routing.RegisterRoute(nameof(Pages.ProductEditorPage), typeof(Pages.ProductEditorPage));
        Routing.RegisterRoute(nameof(Pages.InvoiceEditorPage), typeof(Pages.InvoiceEditorPage));
    }
}
