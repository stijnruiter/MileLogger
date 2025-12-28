using Microsoft.Maui.Controls;

namespace MileLogger;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        MainPage = new AppShell();
    }
}