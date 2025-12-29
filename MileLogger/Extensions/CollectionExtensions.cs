using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace MileLogger.Extensions;

public static class CollectionExtensions
{
    public static void ReplaceItems<T>(this ObservableCollection<T> collection, IEnumerable<T> replacements)
    {
        collection.Clear();
        foreach (var replacement in replacements)
        {
            collection.Add(replacement);
        }
    }
}