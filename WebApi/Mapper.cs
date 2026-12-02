using AutoMapper;
using Entities;
using DTOs;
namespace WebApi
{
    public class Mapper:Profile
    {
       public Mapper()
       {
            CreateMap<User, ToUserDTO>();
            CreateMap<FromUserDTO, User>().ReverseMap();
            CreateMap<FromOrderDTO, Order>().ReverseMap();
            CreateMap<Order,ToOrderDTO>();
            CreateMap<Category, CategoryDTO>().ReverseMap();
            CreateMap<OrderItem, ToOrderItemDTO>().ForCtorParam(nameof(ToOrderItemDTO.ProductName), options => options.MapFrom(oi => oi.Product.ProductName)).ForCtorParam(nameof(ToOrderItemDTO.Price), options => options.MapFrom(oi => oi.Product.Price)).ReverseMap();        
            CreateMap<Product, ProductDTO>().ForCtorParam(nameof(ProductDTO.CategoryName),options => options.MapFrom(p => p.Category.CategoryName)).ReverseMap();
            CreateMap<FromOrderItemDTO, OrderItem>().ReverseMap();
            CreateMap<LoginUserDTO, LoginUser>();

       }
    }
}
