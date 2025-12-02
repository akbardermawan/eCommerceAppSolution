
using AutoMapper;
using eCommerceApp.Application.DTOs.Cart;
using eCommerceApp.Application.DTOs.Category;
using eCommerceApp.Application.DTOs.Identity;
using eCommerceApp.Application.DTOs.Order.Create;
using eCommerceApp.Application.DTOs.Product;
using eCommerceApp.Domain.Entities;
using eCommerceApp.Domain.Entities.Cart;
using eCommerceApp.Domain.Entities.Identity;
using eCommerceApp.Domain.Entities.Order;

namespace eCommerceApp.Application.Mapping
{
    public class MappingConfig : Profile
    {
        public MappingConfig() 
        {
            // Category mappings
            CreateMap<CreateCategory, Category>();
            CreateMap<Category, GetCategory>();

            // Product mappings
            CreateMap<CreateProduct, Product>();
            CreateMap<UpdateProduct, Product>();   // << penting untuk update
            CreateMap<Product, GetProduct>()
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category));

            // User mappings
            CreateMap<CreateUser, AppUser>()
                .ForMember(dest => dest.Fullname, opt => opt.MapFrom(src => src.Fullname))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email));

            // User mappings (Login)
            CreateMap<LoginUser, AppUser>()
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
                .ForAllMembers(opt => opt.Ignore());// pastikan properti lain tidak salah mapping

            //Payment Method
            CreateMap<PaymentMethod, GetPaymentMethod>();

            //cart
            CreateMap<CreateCartDto, CartEntity>();

        }


    }
}
