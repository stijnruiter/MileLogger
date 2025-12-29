using System;
using System.Linq;
using Microsoft.Maui.Controls;
using MileLogger.Database;
using MileLogger.DataModel;
using MileLogger.Service;
using MileLogger.View;
using VehiclePage = MileLogger.View.VehiclePage;

namespace MileLogger;

public partial class AppShell : Shell
{
    private readonly MileDatabase _database;
    private readonly VehicleService _vehicleService;
    private readonly RefuelingService _refuelingService;
    
    public AppShell(MileDatabase database, VehicleService vehicleService, RefuelingService refuelingService)
    {
        _database = database;
        _vehicleService = vehicleService;
        _refuelingService = refuelingService;
        
        InitializeComponent();
        
        Routing.RegisterRoute(nameof(OverviewPage), typeof(OverviewPage));
        Routing.RegisterRoute(nameof(VehiclePage), typeof(VehiclePage));
        Routing.RegisterRoute(nameof(VehicleOverviewPage), typeof(VehicleOverviewPage));
        Routing.RegisterRoute(nameof(RefuelingPage), typeof(RefuelingPage));
        Routing.RegisterRoute(nameof(RefuelingOverviewPage), typeof(RefuelingOverviewPage));
    }

    private async void GenerateDummyDataClicked(object? sender, EventArgs e)
    {
        var result = await DisplayAlert("Are you sure?", "Are you sure you want to create dummy inserts?",  "Yes", "No");
        if (!result)
            return;
    
        var rand = new Random();
        var vehicles = _database.GetAllVehicles();
        for (int i = vehicles.Count; i < 5; i++)
        {
            const string selectfrom = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            _vehicleService.Save(new Vehicle()
            {
                LicensePlate = new string(Enumerable.Range(0, 5).Select(_ => selectfrom[rand.Next(0, selectfrom.Length)]).ToArray()),
                Nickname = new string(Enumerable.Range(0, 10).Select(_ => selectfrom[rand.Next(0, selectfrom.Length)]).ToArray())
            });
        }
    
        vehicles = _database.GetAllVehicles();
    
        for (var i = 0; i < 100; i++)
        {
            var vehicle = vehicles[rand.Next(0, vehicles.Count)];
            var (date, mileage) = _database.GetLatestRefueling(vehicle, 1).SingleOrDefault() is { } refueling
                ? (refueling.Date, refueling.Mileage)
                : (new DateTime(2025, 6, 6), 0);
            date = date.AddDays(rand.Next(0, 10));
            mileage += rand.Next(50, 300);
            var next = new Refueling()
            {
                Date = date,
                Mileage = mileage,
                Created = DateTime.Now,
                Updated = DateTime.Now,
                Price = (decimal)Math.Round(rand.NextDouble() * 25, 2, MidpointRounding.AwayFromZero),
                Volume = (decimal)Math.Round(rand.NextDouble() * 15, 2, MidpointRounding.AwayFromZero),
                VehicleId = vehicle.Id
            };
            _refuelingService.Insert(next);
        }
    }
}