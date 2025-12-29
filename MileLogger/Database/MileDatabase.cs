using System;
using System.Collections.Generic;
using System.Linq;
using MileLogger.DataModel;
using SQLite;

namespace MileLogger.Database;


public class MileDatabase : IRefuelingRepository, IVehicleRepository
{
    private readonly SQLiteConnection _connection;
    
    public MileDatabase(string database)
    {
        _connection = new SQLiteConnection(database, Constants.Flags);
        Init<Vehicle>();
        Init<Refueling>();   
        
        _connection.TableChanged += ConnectionOnTableChanged;
    }


    public event DataModelEventHandler<Vehicle>? VehiclesChanged;
    public event DataModelEventHandler<Refueling>? RefuelingsChanged;
    
    private void ConnectionOnTableChanged(object? sender, NotifyTableChangedEventArgs e)
    {
        if (e.Table.MappedType == typeof(Vehicle))
        {
            OnVehicleChanged(e.Action);
        }
        else if (e.Table.MappedType == typeof(Refueling))
        {
            OnRefuelingChanged(e.Action);
        }
    }

    private void OnVehicleChanged(NotifyTableChangedAction action)
    {
        VehiclesChanged?.Invoke(this, new DataModelEventArgs<Vehicle>() { Action = action});
    }
    
    private void OnRefuelingChanged(NotifyTableChangedAction action)
    {
        RefuelingsChanged?.Invoke(this, new DataModelEventArgs<Refueling>() { Action = action});
    }

    public T? Find<T>(int id) where T : IDataModel, new()
    {
        return _connection.Table<T>().FirstOrDefault(t => t.Id == id);
    }

    private void Init<T>() where T : IDataModel, new() => _connection.CreateTable<T>();

    public List<Vehicle> GetAllVehicles() => _connection.Table<Vehicle>().ToList();

    public List<Refueling> GetLatestRefueling(int count, int offset = 0) => 
        _connection.Table<Refueling>().OrderByDescending(r => r.Date)
            .ThenByDescending(r => r.Mileage).Skip(offset).Take(count).ToList();
    
    public List<Refueling> GetLatestRefueling(Vehicle vehicle, int count, int offset = 0) => 
        _connection.Table<Refueling>().Where(r => r.VehicleId == vehicle.Id).OrderByDescending(r => r.Date)
            .ThenByDescending(r => r.Mileage).Skip(offset).Take(count).ToList();

    public Vehicle? GetVehicle(int vehicleId) => _connection.Table<Vehicle>().FirstOrDefault(r => r.Id == vehicleId);

    public int CountRefueling() => _connection.Table<Refueling>().Count();

    public int CountRefuelingFor(int vehicleId) => _connection.Table<Refueling>().Count(r => r.VehicleId == vehicleId);

    public ServiceResult InsertVehicle(Vehicle vehicle)
    {
        if (vehicle.Id < 0)
            return ServiceResult.Fail("Unable to insert vehicle, id must be zero.");

        var result = _connection.Insert(vehicle);
        if (result != 1)
            return ServiceResult.Fail($"Unable to insert vehicle, result: {result}");

        return ServiceResult.SuccessResult();
    }
    
    public ServiceResult UpdateVehicle(Vehicle vehicle)
    {
        if (vehicle.Id <= 0)
            return ServiceResult.Fail("Unable to update vehicle, id must be positive.");

        var result = _connection.Update(vehicle);
        if (result != 1)
            return ServiceResult.Fail($"Unable to update vehicle, result: {result}");

        return ServiceResult.SuccessResult();
    }

    public ServiceResult DeleteRefuelingsFor(Vehicle vehicle)
    {
        if (vehicle.Id <= 0)
            return ServiceResult.Fail($"Unable to delete refuelings. Id {vehicle.Id} does not exist.");

        var result = _connection.Table<Refueling>().Delete(r => r.VehicleId == vehicle.Id);
        if (result > 0) // Bulk actions do not notify sql connection
        {
            OnRefuelingChanged(NotifyTableChangedAction.Delete);
        }
        return ServiceResult.SuccessResult();
    }

    public ServiceResult DeleteVehicle(Vehicle vehicle)
    {        
        if (vehicle.Id <= 0)
            return ServiceResult.Fail("Unable to update vehicle, id must be positive.");

        var result = _connection.Delete(vehicle);
        if (result != 1)
            return ServiceResult.Fail($"Unable to delete vehicle, result: {result}");

        return ServiceResult.SuccessResult();
    }
    
    public bool MileageExists(Refueling refueling)
    {
        if (refueling.Id <= 0)
            return _connection.Table<Refueling>()
                .Any(r => r.VehicleId == refueling.VehicleId && r.Mileage == refueling.Mileage);
            
        return _connection.Table<Refueling>()
            .Any(r => r.VehicleId == refueling.VehicleId && r.Mileage == refueling.Mileage && r.Id != refueling.Id);
    }

    public Refueling? GetPreviousRefueling(Refueling refueling)
    {
        return _connection.Table<Refueling>()
            .Where(r =>
                r.VehicleId == refueling.VehicleId &&
                (
                    r.Date < refueling.Date.Date ||
                    (r.Date == refueling.Date.Date && r.Mileage < refueling.Mileage)
                ) &&
                r.Id != refueling.Id
            )
            .OrderByDescending(r => r.Date)
            .ThenByDescending(r => r.Mileage)
            .FirstOrDefault();
    }

    public Refueling? GetNextRefueling(Refueling refueling)
    {
        return _connection.Table<Refueling>()
            .Where(r =>
                r.VehicleId == refueling.VehicleId &&
                (
                    r.Date > refueling.Date.Date ||
                    (r.Date == refueling.Date.Date && r.Mileage > refueling.Mileage)
                ) &&
                r.Id != refueling.Id
            )
            .OrderBy(r => r.Date)
            .ThenBy(r => r.Mileage)
            .FirstOrDefault();
    }

    public int GetLastMileage(int vehicleId)
    {
        Init<Refueling>();
        return _connection.Table<Refueling>()
            .Where(r => r.VehicleId == vehicleId)
            .OrderByDescending(r => r.Mileage)
            .FirstOrDefault()?.Mileage ?? 0;
    }
    
    public ServiceResult InsertRefueling(Refueling refueling)
    {
        if (refueling.Id > 0)
            return ServiceResult.Fail("Unable to insert refueling, refueling id must be 0.");
        
        refueling.Created = DateTime.Now;
        refueling.Updated = DateTime.Now;
        
        var sqlResult = _connection.Insert(refueling);
        if (sqlResult == 1)
            return ServiceResult.SuccessResult();

        return ServiceResult.Fail($"Unable to insert '{refueling.Id}', inserted {sqlResult} refuelings.");
    }
    
    public ServiceResult UpdateRefueling(Refueling refueling)
    {
        if (refueling.Id <= 0)
            return ServiceResult.Fail($"Unable to update refueling, refueling id must be positive, but was {refueling.Id}.");
        
        refueling.Updated = DateTime.Now;
        var sqlResult = _connection.Update(refueling);
        if (sqlResult == 1)
            return ServiceResult.SuccessResult();

        return ServiceResult.Fail($"Unable to update '{refueling.Id}', updated {sqlResult} refuelings.");
    }

    public ServiceResult DeleteRefueling(Refueling refueling)
    {
        int sqlResult = _connection.Delete<Refueling>(refueling.Id);
        if (sqlResult != 1)
            return ServiceResult.Fail($"Unable to delete '{refueling.Id}', deleted {sqlResult} refuelings.");

        return ServiceResult.SuccessResult();
    }

    public void BeginTransaction() => _connection.BeginTransaction();
    public void Commit() => _connection.Commit();
    public void Rollback() => _connection.Rollback();
    
    Vehicle? IGetEntity<Vehicle>.Get(int id) => Find<Vehicle>(id);

    Refueling? IGetEntity<Refueling>.Get(int id) => Find<Refueling>(id);
}

public delegate void DataModelEventHandler<T>(object sender, DataModelEventArgs<T> args) where T:IDataModel, new();

public class DataModelEventArgs<T>
{
    public NotifyTableChangedAction Action { get; init; }
}