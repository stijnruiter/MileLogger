using System.Linq;
using MileLogger.Database;
using MileLogger.DataModel;
using MileLogger.Extensions;
using MileLogger.ViewModel;

namespace MileLogger.View;

public class VehicleDisplay : ObservableObject
{
    public Vehicle Vehicle { get; }

    private readonly MileDatabase _database;
    private int? _refuelingCount;
    private Refueling? _lastRefueling;
    private int? _totalDriven;
    private decimal? _totalPrice;
    private decimal? _totalVolume;
    private double? _fuelEfficiency;

    public VehicleDisplay(Vehicle vehicle, MileDatabase database)
    {
        Vehicle = vehicle;
        _database = database;
        ComputeProperties();
    }
    
    private void ComputeProperties()
    {
        // TODO: make async
        _refuelingCount = _database.CountRefuelingFor(Vehicle.Id);
        LastRefueling = _database.GetLatestRefueling(Vehicle, 1).SingleOrDefault();
        
        ComputeTotals();
    }

    private void ComputeTotals()
    {
        const int n = 100;
        var offset = 0;
        var nextBatch = _database.GetLatestRefueling(Vehicle, n, offset);
        var totalDriven = 0;
        decimal totalVolume = 0;
        decimal totalPrice = 0;
        while (nextBatch.Count > 0)
        {
            totalDriven += nextBatch.Sum(r => r.DistanceSinceLast);
            totalVolume += nextBatch.Where(r => r.DistanceSinceLast > 0).Sum(r => r.Volume);
            totalPrice += nextBatch.Where(r => r.DistanceSinceLast > 0).Sum(r => r.Price);
            offset += n;
            
            nextBatch = _database.GetLatestRefueling(Vehicle, n, offset);
        }

        TotalDriven = totalDriven;
        TotalVolume = totalVolume;
        TotalPrice =  totalPrice;

        FuelEfficiency = NumericExtensions.ComputeEfficiency(totalVolume, totalDriven);

    }

    public int? RefuelingCount
    {
        get => _refuelingCount;
        private set => SetField(ref _refuelingCount, value);
    }
    
    public Refueling? LastRefueling
    {
        get => _lastRefueling;
        private set
        {
            SetField(ref _lastRefueling, value);
            OnPropertyChanged(nameof(OdoMeter));
        }
    }

    public int? OdoMeter => _lastRefueling?.Mileage;

    public int? TotalDriven
    {
        get => _totalDriven;
        private set => SetField(ref _totalDriven, value);
    }

    public decimal? TotalVolume
    {
        get => _totalVolume;
        private set => SetField(ref _totalVolume, value);
    }

    public decimal? TotalPrice
    {
        get => _totalPrice;
        private set => SetField(ref _totalPrice, value);
    }

    public double? FuelEfficiency
    {
        get => _fuelEfficiency;
        private set => SetField(ref _fuelEfficiency, value);
    }
}