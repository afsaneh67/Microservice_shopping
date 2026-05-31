using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Catalog.Application.Commands.Products;
using Catalog.Application.Response;
using Catalog.Core.Common;
using Catalog.Core.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Catalog.Application.Mapper;
public class ProfileMapper : Profile
{
    public ProfileMapper()
    {
        CreateMap<BrandResponses, ProductBrand>().ReverseMap();
        CreateMap<TypeRespones, ProductType>().ReverseMap();
        CreateMap<ProductResponses, Product>().ReverseMap();
        CreateMap<CreateProductCommand, Product>().ReverseMap();
        CreateMap<UpdateProductCommand, Product>().ReverseMap();
        CreateMap<Pagination<Product>, Pagination<ProductResponses>>().ReverseMap();
    }
}
