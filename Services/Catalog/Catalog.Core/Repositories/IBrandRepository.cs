using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Catalog.Core.Entities;

namespace Catalog.Core.Repositories;
public interface IBrandRepository
{
    Task<IEnumerable<ProductBrand>> GetProductBrands();
}
