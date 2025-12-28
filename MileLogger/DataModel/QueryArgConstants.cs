using System.Collections.Generic;

namespace MileLogger.DataModel;

public static class QueryArgConstants
{
    public const string ArgumentId = "id";
    
    public static Dictionary<string, object> Create(int id) => new() { [ArgumentId] = id };
    
}