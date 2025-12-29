using System.Collections.Generic;

namespace MileLogger.DataModel;

public static class QueryArgConstants
{
    public const string ArgumentId = "id";
    public const string ArgumentObject = "object";
    
    public static Dictionary<string, object> Create(int id) => new() { [ArgumentId] = id };
    public static Dictionary<string, object> CreateObj(object obj) => new() { [ArgumentObject] = obj };
    
}