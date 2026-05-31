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
public class TypeRepository(ICatalogContext context) : ITypeRepository
    {
        public async Task<IEnumerable<ProductType>> GetProductTypes()
        {
            return await context.Types.Find(x => true).ToListAsync();
        }
    }

