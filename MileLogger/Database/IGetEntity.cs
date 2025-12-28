using MileLogger.DataModel;

namespace MileLogger.Database;

public interface IGetEntity<out T> where T : IDataModel, new()
{ 
    T? Get(int id);
}