using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Catalog.Core.Entities;
using MongoDB.Driver;

namespace Catalog.Infrustucture.Data;
public static class BrandSeedData
{
    public static void SeedData(IMongoCollection<ProductBrand> collection)
    {
        var exitColloection = collection.Find(x => true).Any();
        if (exitColloection) return;
        var pathJson = Path.Combine(AppContext.BaseDirectory, "Data", "SeedData", "brands.json");
        if (!File.Exists(pathJson))
        {
            throw new Exception($"nof found path:{pathJson}");
        }
        var dataText = File.ReadAllText(pathJson);
        var brand = JsonSerializer.Deserialize<List<ProductBrand>>(dataText);
        if (brand != null)
            collection.InsertMany(brand);
    }
}


