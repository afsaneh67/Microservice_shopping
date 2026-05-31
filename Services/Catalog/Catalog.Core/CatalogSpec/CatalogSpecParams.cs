using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Catalog.Core.Common;

namespace Catalog.Core.CatalogSpec
{
    public class CatalogSpecParams : CommonSpecParams
    {
        public string BrandId { get; set; }
        public string TypeId { get; set; }
    }
}
