using System;
using MileLogger.Database;
using SQLite;

namespace MileLogger.DataModel;

public class Vehicle : IDataModel
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    
    [MaxLength(50)]
    public string Nickname { get; set; } = string.Empty;

    [MaxLength(20)]
    public string LicensePlate { get; init; } = string.Empty;
    
    public DateTime Created { get; set; }
    public DateTime Updated { get; set; }
}