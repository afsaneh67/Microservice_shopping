using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Catalog.Core.Entities;
using MongoDB.Driver;

namespace Catalog.Infrustucture.Data;
public static class TypeSeedData
{
    public static void SeedData(IMongoCollection<ProductType> collection)
    {
        var existCollection = collection.Find(x => true).Any();
        if (existCollection) return;
        var pathJson = Path.Combine(AppContext.BaseDirectory, "Data", "SeedData", "types.json");
        if (!File.Exists(pathJson))
        {
            throw new Exception($"not found path:{pathJson}");
        }

        var dataText = File.ReadAllText(pathJson);
        var types = JsonSerializer.Deserialize<List<ProductType>>(dataText);
        if (types != null)
        {
            collection.InsertMany(types);
        }
    }
}