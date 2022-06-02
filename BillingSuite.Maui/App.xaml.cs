using BillingSuite.Pages;

namespace BillingSuite;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        MainPage = new AppShell();
    }
}
