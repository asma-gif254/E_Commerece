using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerece_Application.DTOS;
using E_Commerece_Domain.Entities.Products;

namespace E_Commerece_Application.Profiles
{
    public class ProductProfiles: AutoMapper.Profile
    {
        public ProductProfiles()
        {
            CreateMap<ProductBrand, ProductBrand>();
            CreateMap<ProductType, TypeDto>();
            CreateMap<Product, ProductDto>()
               .ForMember(dest => dest.ProductBrand, opt => opt.MapFrom(src => src.ProductBrand.Name))
               .ForMember(dest => dest.ProductType, opt => opt.MapFrom(src => src.ProductType.Name));

        }
    }
}
