using System;
using System.ComponentModel.DataAnnotations.Schema;
using MileLogger.Database;
using SQLite;

namespace MileLogger.DataModel;

public class Refueling : IDataModel
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    
    [Indexed]
    [Indexed(Constants.VehicleDateIndexName, 1)]
    [Indexed(Constants.VehicleMileageIndexName, 1)]
    [ForeignKey(nameof(Vehicle))]
    public int VehicleId { get; set; }
    
    [Indexed(Constants.VehicleMileageIndexName, 2)]
    public int Mileage { get; set; }
    
    [Indexed(Constants.VehicleDateIndexName, 2)]
    public DateTime Date { get; set; }
    
    public decimal Price { get; set; }
    public decimal Volume { get; set; }
    
    public DateTime Created { get; set; }
    public DateTime Updated { get; set; }
    
    public int DistanceSinceLast { get; set; }
    public decimal FuelEfficiency { get; set; }
}