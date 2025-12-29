using System;
using System.Collections.Generic;
using MileLogger.Database;
using MileLogger.DataModel;

namespace MileLogger.Service;

public sealed class OverviewService(MileDatabase database)
{
    public List<Vehicle> GetAllVehicles() => database.GetAllVehicles();

    public List<Refueling> GetLatestRefueling(int n) => database.GetLatestRefueling(n);

    public event DataModelEventHandler<Vehicle> OnVehiclesUpdated
    {
        add => database.VehiclesChanged +=  value;
        remove => database.VehiclesChanged -=  value;
    }
    
    public event DataModelEventHandler<Refueling> OnRefuelingsUpdated
    {
        add => database.RefuelingsChanged +=  value;
        remove => database.RefuelingsChanged -=  value;
    }
}