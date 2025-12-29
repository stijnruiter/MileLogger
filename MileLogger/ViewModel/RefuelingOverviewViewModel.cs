using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using MileLogger.Database;
using MileLogger.DataModel;

namespace MileLogger.ViewModel;

public class RefuelingOverviewViewModel : ObservableViewModel
{
    private readonly MileDatabase _database;
    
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

        LoadNextBatch();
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
    
    
    private int _remainingItemsThreshold = 5;
    public int RemainingItemsThreshold
    {
        get => _remainingItemsThreshold;
        set => SetField(ref _remainingItemsThreshold, value);
    }

    public ObservableCollection<Vehicle> Vehicles { get; }
    
    private Vehicle? _selectedVehicle;
    public Vehicle? SelectedVehicle
    {
        get => _selectedVehicle;
        set
        {
            SetField(ref _selectedVehicle, value);
            _offset = 0;
            Items.Clear();
            LoadNextBatch();
        }
    }
}