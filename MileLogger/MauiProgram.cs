using System;
using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;
using MileLogger.Database;
using MileLogger.Service;
using MileLogger.View;
using MileLogger.ViewModel;
using VehiclePage = MileLogger.View.VehiclePage;

namespace MileLogger;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        
        AppDomain.CurrentDomain.UnhandledException += (sender, args) => 
        {
            Trace.WriteLine(args.ExceptionObject.ToString(), "Unhandled exception");
        };
        
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });
        
        builder.Services.AddSingleton<AppShell>();

        builder.Services.AddSingleton<OverviewPage>();
        builder.Services.AddSingleton<OverviewViewModel>();

        builder.Services.AddTransient<VehiclePage>();
        builder.Services.AddTransient<VehicleViewModel>();
        builder.Services.AddTransient<VehicleOverviewPage>();
        builder.Services.AddTransient<VehicleOverviewViewModel>();

        builder.Services.AddTransient<RefuelingPage>();
        builder.Services.AddTransient<RefuelingViewModel>();
        builder.Services.AddTransient<RefuelingOverviewPage>();
        builder.Services.AddTransient<RefuelingOverviewViewModel>();

        builder.Services.AddSingleton(new MileDatabase(Constants.DatabasePath));
        builder.Services.AddSingleton<IRefuelingRepository>(p => p.GetRequiredService<MileDatabase>());
        builder.Services.AddSingleton<IVehicleRepository>(x => x.GetRequiredService<MileDatabase>());
        
        builder.Services.AddSingleton<OverviewService>();
        
        
        builder.Services.AddSingleton<VehicleService>();        
        builder.Services.AddSingleton<RefuelingService>();        

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}