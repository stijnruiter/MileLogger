using Microsoft.Maui.Controls;
using MileLogger.View;
using VehiclePage = MileLogger.View.VehiclePage;

namespace MileLogger;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        
        Routing.RegisterRoute(nameof(OverviewPage), typeof(OverviewPage));
        Routing.RegisterRoute(nameof(VehiclePage), typeof(VehiclePage));
        Routing.RegisterRoute(nameof(RefuelingPage), typeof(RefuelingPage));
        Routing.RegisterRoute(nameof(RefuelingOverviewPage), typeof(RefuelingOverviewPage));
    }
}