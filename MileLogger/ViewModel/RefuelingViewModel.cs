using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using MileLogger.DataModel;
using MileLogger.Extensions;
using MileLogger.Service;

namespace MileLogger.ViewModel;

public class RefuelingViewModel : ObservableModifyViewModel<Refueling>
{
    private readonly RefuelingService _service;
    
    public RefuelingViewModel(VehicleService vehicleService, RefuelingService refuelingService) : base(refuelingService)
    {
        _service = refuelingService;
        Vehicles = vehicleService.GetAllVehicles();
        if (Vehicles.Count == 1)
        {
            SelectedVehicle = Vehicles[0];
        }
    }

    protected override void DataModelLoaded(Refueling refueling)
    {
        // TODO: Handle when Vehicle does not exist
        SelectedVehicle = Vehicles.SingleOrDefault(l => l.Id == refueling.VehicleId);
        Date = refueling.Date;
        Mileage = refueling.Mileage.ToDouble();
        Price = refueling.Price.ToDouble();
        Volume = refueling.Volume.ToDouble();
    }

    protected override async Task DeleteAsync()
    {
        var userConfirmed = await Shell.Current.DisplayAlert("Are you sure?", "Deleting cannot be undone.", "Yes", "No");
        if (!userConfirmed)
            return;

        if (DataModel is not null)
        {
            var result = _service.Delete(DataModel);
            if (!result.Success)
            {
                await Shell.Current.DisplayAlert("Error", result.Error, "Ok");
                return;
            }
        }

        await Shell.Current.GoToAsync("..");
    }
    
    protected override bool CanSave() => SelectedVehicle is not null;

    private bool _saved;
    protected override async Task SaveAsync()
    {
        if (_saved || SelectedVehicle is null)
            return;

        var refueling = DataModel ?? new Refueling
        {
            VehicleId = SelectedVehicle.Id,
            Created = DateTime.Now
        };

        refueling.Date = Date.Date;
        refueling.Mileage = Mileage.ToInt();
        refueling.Price = Price.ToDecimal(decimalPlaces: 2);
        refueling.Volume = Volume.ToDecimal(decimalPlaces: 2);

        var result = _service.Save(refueling);
        if (!result.Success)
        {
            await Shell.Current.DisplayAlert("Unable to save", result.Error, "Ok");
            return;
        }

        _saved = true;
        await Shell.Current.GoToAsync("..");
    }
    
    public List<Vehicle> Vehicles { get; }

    public Vehicle? SelectedVehicle
    {
        get => _selectedVehicle;
        set
        {
            SetField(ref _selectedVehicle, value);
            SaveCommand.ChangeCanExecute();
        }
    }

    public DateTime Date
    {
        get => _date;
        set => SetField(ref _date, value);
    }

    public double Price
    {
        get => _price;
        set => SetField(ref _price, value);
    }

    public double Mileage
    {
        get => _mileage;
        set => SetField(ref _mileage, value);
    }
    
    public double Volume
    {
        get => _volume;
        set => SetField(ref _volume, value);
    }
    
    private Vehicle? _selectedVehicle;
    private double _mileage;
    private double _price;
    private double _volume;
    private DateTime _date = DateTime.Today;
}