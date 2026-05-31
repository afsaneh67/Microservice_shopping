using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Catalog.Core.Entities;
using Catalog.Core.Repositories;
using Catalog.Infrustucture.Data;
using MongoDB.Driver;

namespace Catalog.Infrustucture.Repositories;
public class BrandRepository(ICatalogContext context) : IBrandRepository
{
    public async Task<IEnumerable<ProductBrand>> GetProductBrands()
    {
        return await context.Brands.Find(x => true).ToListAsync();
    }
}
