using System;
using System.Collections.Generic;
using MileLogger.Database;
using MileLogger.DataModel;

namespace MileLogger.Service;

public class VehicleService(IVehicleRepository database) : IGetEntity<Vehicle>
{
    public List<Vehicle> GetAllVehicles() => database.GetAllVehicles();

    public Vehicle? Get(int id) => database.Get(id);

    public ServiceResult Save(Vehicle vehicle)
    {
        if (vehicle.Id == 0)
            return database.InsertVehicle(vehicle);

        return database.UpdateVehicle(vehicle);
    }

    public ServiceResult Delete(Vehicle vehicle)
    {
        try
        {
            database.BeginTransaction();

            var result = database.DeleteVehicle(vehicle);
            if (!result.Success)
                return result;

            result = database.DeleteRefuelingsFor(vehicle);
            if (!result.Success)
                return result;

            database.Commit();
            return ServiceResult.SuccessResult();
        }
        catch (Exception e)
        {
            database.Rollback();;
            return ServiceResult.Fail(e.ToString());
        }
        finally
        {
            database.Rollback();
        }
    }

    public int CountRefuelingFor(Vehicle vehicle) => database.CountRefuelingFor(vehicle.Id);
}
