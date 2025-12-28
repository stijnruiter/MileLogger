using System;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using MileLogger.DataModel;
using MileLogger.Service;

namespace MileLogger.ViewModel;

public class VehicleViewModel(VehicleService service) : ObservableModifyViewModel<Vehicle>(service)
{
    protected override void DataModelLoaded(Vehicle vehicle)
    {
        Nickname = vehicle.Nickname;
        LicensePlate = vehicle.LicensePlate;
    }

    protected override async Task DeleteAsync()
    {
        if (DataModel is null)
            return;
        
        var count = service.CountRefuelingFor(DataModel);
        
        var result = await Shell.Current.DisplayAlert("Are you sure?", $"Deleting cannot be undone. This will also delete {count} refuelings.", "Yes", "No");
        if (!result)
            return;
        
        var deleteResult = service.Delete(DataModel);
        if (!deleteResult.Success)
        {
            await Shell.Current.DisplayAlert("Error deleting vehicle", deleteResult.Error, "OK");
            return;
        }
        
            
        await Shell.Current.GoToAsync("..");
    }

    protected override async Task SaveAsync()
    {
        var vehicle = DataModel ?? new Vehicle()
        {
            LicensePlate = LicensePlate,
            Created = DateTime.Now
        };
        vehicle.Nickname = Nickname;
        vehicle.Updated = DateTime.Now;
        var result = service.Save(vehicle);
        if (!result.Success)
        {
            await Shell.Current.DisplayAlert("Error saving vehicle", result.Error, "OK");
            return;
        }
        await Shell.Current.GoToAsync("..");
    }
    
    public string Nickname
    {
        get => _nickname;
        set => SetField(ref _nickname, value);
    }

    public string LicensePlate
    {
        get => _licensePlate;
        set => SetField(ref _licensePlate, value);
    }

    private string _nickname = string.Empty;
    private string _licensePlate = string.Empty;
}