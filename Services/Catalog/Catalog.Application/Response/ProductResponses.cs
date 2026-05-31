using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catalog.Application.Response;
public class ProductResponses
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Summary { get; set; }
    public string Description { get; set; }
    public string ImageFile { get; set; }

    public decimal Price { get; set; }


    public BrandResponses Brands { get; set; }
    public TypeRespones Types { get; set; }
}

