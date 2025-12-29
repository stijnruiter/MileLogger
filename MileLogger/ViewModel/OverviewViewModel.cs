using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Maui.Controls;
using MileLogger.Database;
using MileLogger.DataModel;
using MileLogger.Extensions;
using MileLogger.Service;
using MileLogger.View;
using VehiclePage = MileLogger.View.VehiclePage;

namespace MileLogger.ViewModel;

public partial class OverviewViewModel : ObservableViewModel
{
    
    public OverviewViewModel(OverviewService overviewService)
    {
        _overviewService = overviewService;
        Vehicles = new ObservableCollection<Vehicle>(_overviewService.GetAllVehicles());
        RefuelingList = new ObservableCollection<Refueling>(_overviewService.GetLatestRefueling(10));
        GoToVehicleCommand = new Command(GoToModifyPage<VehiclePage>);
        GoToRefuelingCommand  = new Command(GoToModifyPage<RefuelingPage>, CanAddRefueling);
        GoToRefuelingOverviewCommand  = new Command(GoToModifyPage<RefuelingOverviewPage>);
        Vehicles.CollectionChanged += delegate { GoToRefuelingCommand.ChangeCanExecute(); };
        _overviewService.OnVehiclesUpdated += UpdateVehicleView;
        _overviewService.OnRefuelingsUpdated += UpdateRefuelingView;

        UpdateStatistics();
    }

    public Command GoToRefuelingOverviewCommand { get; }

    private void UpdateRefuelingView(object? sender, DataModelEventArgs<Refueling> e)
    {
        RefuelingList.ReplaceItems(_overviewService.GetLatestRefueling(10));
        UpdateStatistics();
    }

    private void UpdateVehicleView(object? sender, DataModelEventArgs<Vehicle> e)
    {
        Vehicles.ReplaceItems(_overviewService.GetAllVehicles());
        UpdateStatistics();
    }
    
    // For now, I intentionally do not catch any exceptions, I want to app to fail on exception
    // Await is necessary here to throw any exceptions
    private bool _isNavigating = false;
    private async void GoToModifyPage<T>(object? parameter) where T : ContentPage
    {        
        if(_isNavigating)
            return;

        try
        {
            _isNavigating = true;
            var routeName = typeof(T).Name;
            if (parameter is int modelId)
            {
                await Shell.Current.GoToAsync(routeName, QueryArgConstants.Create(modelId));
                return;
            }
        
            await Shell.Current.GoToAsync(routeName);
        }
        finally
        {
            _isNavigating = false;
        }
    }

    private bool CanAddRefueling(object? parameter) => Vehicles.Count > 0;

    private void UpdateStatistics()
    {
        var totalDriven = 0;
        decimal totalVolume = 0;
        decimal totalPrice = 0;
        totalDriven += RefuelingList.Sum(r => r.DistanceSinceLast);
        totalPrice += RefuelingList.Where(r => r.DistanceSinceLast > 0).Sum(r => r.Price);
        totalVolume += RefuelingList.Where(r => r.DistanceSinceLast > 0).Sum(r => r.Volume);

        TotalPrice = totalPrice;
        TotalVolume = totalVolume;
        FuelEconomy = (float)totalVolume / totalDriven * 100;
        TotalDriven = totalDriven;
    }

    public int TotalDriven
    {
        get => _totalDriven;
        set => SetField(ref _totalDriven, value);
    }

    public float FuelEconomy
    {
        get => _fuelEconomy;
        set => SetField(ref _fuelEconomy, value);
    }

    public decimal TotalPrice
    {
        get => _totalPrice;
        set => SetField(ref _totalPrice, value);
    }
    
    public decimal TotalVolume
    {
        get => _totalVolume;
        set => SetField(ref _totalVolume, value);
    }
    
    public Command GoToVehicleCommand { get; }
    public Command GoToRefuelingCommand { get; }
    
    public ObservableCollection<Vehicle> Vehicles { get; }
    public ObservableCollection<Refueling> RefuelingList { get; }
    
    private int _totalDriven;
    private float _fuelEconomy;
    private decimal _totalPrice, _totalVolume;
    private readonly OverviewService _overviewService;
}