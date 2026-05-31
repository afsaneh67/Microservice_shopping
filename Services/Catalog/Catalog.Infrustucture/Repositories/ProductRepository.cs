using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Catalog.Core.CatalogSpec;
using Catalog.Core.Common;
using Catalog.Core.Entities;
using Catalog.Core.Repositories;
using Catalog.Infrustucture.Data;
using MongoDB.Driver;

namespace Catalog.Infrustucture.Repositories;

public class ProductRepository(ICatalogContext context) : IProductRepository
{
    public async Task<Product> CreateProduct(Product product)
    {
        context.Products.InsertOneAsync(product);
        return product;
    }
    public async Task<bool> UpdateProduct(Product product)
    {
        var result = await context.Products.ReplaceOneAsync(x => x.Id == product.Id, product);
        return result.IsAcknowledged && result.ModifiedCount > 0;
    }
    public async Task<bool> DeleteProduct(Product product)
    {
        return await DeleteProduct(product.Id);
    }

    public async Task<bool> DeleteProduct(string id)
    {

        var result = await context.Products.DeleteOneAsync(x => x.Id == id);
        return result.IsAcknowledged && result.DeletedCount > 0;
    }

    public async Task<Product> GetProductById(string id)
    {
        return await context.Products.Find(x => x.Id == id).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Product>> GetProductByName(string name)
    {
        return await context.Products.Find(x => x.Name == name).ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetProducts()
    {
        return await context.Products.Find(x => true).ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetProductsByBrandId(string typeId)
    {
        return await context.Products.Find(x => x.Brands.Id == typeId).ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetProductsByBrandName(string brand)
    {
        return await context.Products.Find(x => x.Brands.Name == brand).ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetProductsByTypeId(string id)
    {
        return await context.Products.Find(x => x.Types.Id == id).ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetProductsByTypeName(string type)
    {
        return await context.Products.Find(x => x.Types.Name == type).ToListAsync();
    }

    public async Task<Pagination<Product>> GetProductsSpec(CatalogSpecParams spec)
    {
        var builder = Builders<Product>.Filter;
        var filter = builder.Empty;
        if (!string.IsNullOrEmpty(spec.Search))
        {
            filter &=builder.Where(x=>x.Name.ToLower().Contains(spec.Search.ToLower()));
        }

        if (!string.IsNullOrEmpty(spec.BrandId))
        {
            filter &= builder.Eq(x => x.Brands.Id , spec.BrandId);
        }

        if (!string.IsNullOrEmpty(spec.TypeId))
        {
            filter &= builder.Eq(x => x.Types.Id, spec.TypeId);
        }

        //sort
        var sort = Builders<Product>.Sort.Ascending(x => x.Name);
        if(!string.IsNullOrEmpty(spec.Sort))
        {
            switch(spec.Sort)
            {
                case "priceAsc":
                    sort = Builders<Product>.Sort.Ascending(x => x.Price);
                    break;
                case "priceDesc":
                    sort = Builders<Product>.Sort.Descending(x => x.Price);
                    break;
                default:
                    sort = Builders<Product>.Sort.Ascending(x => x.Name);
                    break;
            }
        }
        //end sort
        var data =await context.Products.Find(filter)
            .Sort(sort)
            .Skip(spec.PageSize * (spec.PageIndex - 1))
            .Limit(spec.PageSize)
            .ToListAsync();

        var totalItems = await context.Products.CountDocumentsAsync(filter);

        return new Pagination<Product>(spec.PageIndex, spec.PageSize, totalItems, data);
    }
}
