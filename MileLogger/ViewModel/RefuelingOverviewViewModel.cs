using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using MileLogger.Database;
using MileLogger.DataModel;
using MileLogger.Extensions;
using MileLogger.View;

namespace MileLogger.ViewModel;

public class RefuelingOverviewViewModel : ObservableObject, IDisposable
{
    private readonly MileDatabase _database;
    
    public Command EditRefuelingCommand { get; }

    public Command CreateRefuelingCommand { get; }
    
    public ObservableCollection<Refueling> Items { get; } = new();

    public ICommand LoadMoreCommand { get; }

    private const int LoadBatchSize = 20;
    private int _offset;
    
    private bool _isLoadingMore;

    public RefuelingOverviewViewModel(MileDatabase database)
    {
        _database =  database;
        LoadMoreCommand = new Command(LoadNextBatch);
        Vehicles = new ObservableCollection<Vehicle>(database.GetAllVehicles());
        SelectedVehicle = null;
        CreateRefuelingCommand = new Command(async void () => await Shell.Current.GoToAsync(nameof(RefuelingPage)));
        EditRefuelingCommand = new Command(async void (arg) =>
        {
            await Shell.Current.GoToAsync(nameof(RefuelingPage),
                QueryArgConstants.Create((int)arg));
        });
    }

    public void AttachEvents()
    {
        _database.RefuelingsChanged += UpdateRefueling;
    }

    public void DetachEvents()
    {
        _database.RefuelingsChanged -= UpdateRefueling;
    }

    private void LoadNextBatch()
    {
        if (_isLoadingMore)
            return;
        
        _isLoadingMore = true;

        var nextBatch =
            SelectedVehicle is null
                ? _database.GetLatestRefueling(LoadBatchSize, _offset)
                : _database.GetLatestRefueling(SelectedVehicle, LoadBatchSize, _offset); 
        _offset += LoadBatchSize;

        foreach (var item in nextBatch)
        {
            Items.Add(item);
        }

        _isLoadingMore = false;
    }

    public void ResetVehicles()
    {
        SelectedVehicle = null;
        Vehicles.ReplaceItems(_database.GetAllVehicles());
    }
    

    public void ReloadNewBatch()
    {
        _offset = 0;
        Items.Clear();
        LoadNextBatch();
        
        TotalNumberOfRefuelings = _selectedVehicle is null
            ? _database.CountRefueling()
            : _database.CountRefuelingFor(_selectedVehicle.Id);
    }
    
    
    private int _remainingItemsThreshold = 5;
    public int RemainingItemsThreshold
    {
        get => _remainingItemsThreshold;
        set => SetField(ref _remainingItemsThreshold, value);
    }

    public ObservableCollection<Vehicle> Vehicles { get; }
    
    private Vehicle? _selectedVehicle;
    private int _totalNumberOfRefuelings;

    public Vehicle? SelectedVehicle
    {
        get => _selectedVehicle;
        set
        {
            SetField(ref _selectedVehicle, value);
            ReloadNewBatch();
        }
    }

    public int TotalNumberOfRefuelings
    {
        get => _totalNumberOfRefuelings;
        set => SetField(ref _totalNumberOfRefuelings, value);
    }

    public void Dispose() => _database.RefuelingsChanged -= UpdateRefueling;

    private void UpdateRefueling(object sender, DataModelEventArgs<Refueling> args) => ReloadNewBatch();
}