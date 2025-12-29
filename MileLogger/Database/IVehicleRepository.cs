using System.Collections.Generic;
using MileLogger.DataModel;

namespace MileLogger.Database;


public interface IVehicleRepository : IGetEntity<Vehicle>
{
    int CountRefueling();
    int CountRefuelingFor(int dataModelId);
    void Rollback();
    void Commit();
    ServiceResult DeleteRefuelingsFor(Vehicle vehicle);
    ServiceResult DeleteVehicle(Vehicle vehicle);
    void BeginTransaction();
    ServiceResult UpdateVehicle(Vehicle vehicle);
    ServiceResult InsertVehicle(Vehicle vehicle);
    List<Vehicle> GetAllVehicles();
}