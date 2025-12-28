using System;

namespace MileLogger.DataModel;

public interface IDataModel
{
    public int Id { get; }
    public DateTime Created { get; }
    public DateTime Updated { get; }
}