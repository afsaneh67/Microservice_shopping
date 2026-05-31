using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Catalog.Core.Entities;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;

namespace Catalog.Infrustucture.Data;
public class CatalogContext : ICatalogContext
{
    public IMongoCollection<Product> Products { get; }

    public IMongoCollection<ProductBrand> Brands { get; }

    public IMongoCollection<ProductType> Types { get; }

    public CatalogContext(IConfiguration configuration)
    {
        var client = new MongoClient(configuration.GetValue<string>("DataBaseSettings:ConnectionStrings"));
        var dataBase = client.GetDatabase(configuration.GetValue<string>("DataBaseSettings:DatabaseName"));
        Products = dataBase.GetCollection<Product>(configuration.GetValue<string>("DataBaseSettings:CollectionName"));
        Types = dataBase.GetCollection<ProductType>(configuration.GetValue<string>("DataBaseSettings:TypesCollection"));
        Brands = dataBase.GetCollection<ProductBrand>(configuration.GetValue<string>("DataBaseSettings:BrandsCollection"));


        ProductSeedData.SeedData(Products);
        TypeSeedData.SeedData(Types);
        BrandSeedData.SeedData(Brands);


    }
}


