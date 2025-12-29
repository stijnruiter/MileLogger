using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Maui.Controls;
using MileLogger.Database;
using MileLogger.DataModel;
using MileLogger.Extensions;
using MileLogger.Service;
using MileLogger.View;

namespace MileLogger.ViewModel;

public class VehicleOverviewViewModel
{
    public VehicleOverviewViewModel(MileDatabase database, VehicleService service)
    {
        _database = database;
        _service = service;
        CreateVehicleCommand = new Command(async void () => await Shell.Current.GoToAsync(nameof(VehiclePage)));
        EditRefuelingCommand = new Command(async void (arg) => await Shell.Current.GoToAsync(nameof(VehiclePage), QueryArgConstants.Create((int)arg)));

        Vehicles = new ObservableCollection<VehicleDisplay>(database.GetAllVehicles()
            .Select(v => new VehicleDisplay(v, database)));
    }
    
    public ObservableCollection<VehicleDisplay> Vehicles { get; }
    public Command CreateVehicleCommand { get; }
    public Command EditRefuelingCommand { get; }

    private readonly MileDatabase _database;
    private readonly VehicleService _service;

    public void Reload()
    {
        Vehicles.ReplaceItems(_database.GetAllVehicles()
            .Select(v => new VehicleDisplay(v, _database)));
    }

    private void Reload(object sender, DataModelEventArgs<Vehicle> args) => Reload();

    public void AttachEvents()
    {
        _database.VehiclesChanged += Reload;
    }

    public void DetachEvents()
    {
        _database.VehiclesChanged -= Reload;
    }
}