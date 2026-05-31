using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Catalog.Core.Entities;
using MongoDB.Driver;

namespace Catalog.Infrustucture.Data;
public static class ProductSeedData
{
    public static void SeedData(IMongoCollection<Product> collection)
    {
        var exitCollection = collection.Find(x => true).Any();
        if (exitCollection) return;
        var pathJson = Path.Combine(AppContext.BaseDirectory, "Data", "SeedData", "products.json");
        if (!File.Exists(pathJson))
        {
            throw new Exception($"not found path:{pathJson}");
        }
        var dataText = File.ReadAllText(pathJson);
        if (dataText != null)
        {
            var products = JsonSerializer.Deserialize<List<Product>>(dataText);
            collection.InsertMany(products);
        }
    }


}

