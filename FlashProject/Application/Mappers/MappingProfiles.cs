using Application.DTOs.Product;
using Application.IdentityModels;
using AutoMapper;
using Domain.Entities;
using Domain.Entities.IdentityEntities;

namespace Application.Mappers
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            #region Role
            CreateMap<RegisterModel, ApplicationUser>();
            #endregion

            #region Product
            CreateMap<Product, ReadProductDto>().ReverseMap();
            CreateMap<CreateProductDto, Product>();
            CreateMap<UpdateProductDto, Product>().ReverseMap();
            #endregion
        }
    }
}
