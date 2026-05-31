using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Catalog.Core.CatalogSpec;
using Catalog.Core.Common;
using Catalog.Core.Entities;

namespace Catalog.Core.Repositories;
  public interface IProductRepository
{
    Task<Pagination<Product>> GetProductsSpec(CatalogSpecParams spec);
    Task<IEnumerable<Product>> GetProducts();
    Task<Product> GetProductById(string id);
    Task<IEnumerable<Product>> GetProductByName(string name);
    Task<IEnumerable<Product>> GetProductsByTypeId(string id);
    Task<IEnumerable<Product>> GetProductsByTypeName(string type);
    Task<IEnumerable<Product>> GetProductsByBrandId(string typeId);
    Task<IEnumerable<Product>> GetProductsByBrandName(string brand);
    Task<bool> UpdateProduct(Product product);
    Task<bool> DeleteProduct(Product product);
    Task<bool> DeleteProduct(string id);
    Task<Product> CreateProduct(Product product);


}
