using AutoMapper;
using OnlineStoreApi.Dtos;
using OnlineStoreApi.Models;

namespace OnlineStoreApi.Mapping;


public class MappingProfile : Profile
{
    public MappingProfile()
    {
       
        CreateMap<Role, RoleDto>();
        CreateMap<Category, CategoryDto>();
        CreateMap<User, UserDto>();                 
        CreateMap<Product, ProductDto>();           
        CreateMap<Product, ProductShortDto>();
        CreateMap<Cart, CartDto>();                 
        CreateMap<CartItem, CartItemDto>();         
        CreateMap<Order, OrderDto>();               
        CreateMap<OrderItem, OrderItemDto>();       
        CreateMap<Reservation, ReservationDto>()
            .ForMember(d => d.IsActive, o => o.MapFrom(s => s.ReleasedAt == null));

        
        CreateMap<CreateRoleDto, Role>();
        CreateMap<UpdateRoleDto, Role>();
        PatchMap<PatchRoleDto, Role>();

      
        CreateMap<CreateCategoryDto, Category>();
        CreateMap<UpdateCategoryDto, Category>();
        PatchMap<PatchCategoryDto, Category>();

        
        CreateMap<CreateUserDto, User>().ForMember(d => d.PasswordHash, o => o.Ignore());
        CreateMap<UpdateUserDto, User>().ForMember(d => d.PasswordHash, o => o.Ignore());
        CreateMap<PatchUserDto, User>()
            .ForMember(d => d.PasswordHash, o => o.Ignore())
            .ForAllMembers(o => o.Condition((src, dest, srcMember) => srcMember != null));

        
        CreateMap<CreateProductDto, Product>();
        CreateMap<UpdateProductDto, Product>();
        PatchMap<PatchProductDto, Product>();

        
        CreateMap<CreateCartDto, Cart>();
        CreateMap<UpdateCartDto, Cart>();
        PatchMap<PatchCartDto, Cart>();

        
        CreateMap<CreateCartItemDto, CartItem>();
        CreateMap<UpdateCartItemDto, CartItem>();
        PatchMap<PatchCartItemDto, CartItem>();

        
        CreateMap<CreateOrderDto, Order>();
        CreateMap<UpdateOrderDto, Order>();
        PatchMap<PatchOrderDto, Order>();

       
        CreateMap<CreateOrderItemDto, OrderItem>();
        CreateMap<UpdateOrderItemDto, OrderItem>();
        PatchMap<PatchOrderItemDto, OrderItem>();

        
        CreateMap<CreateReservationDto, Reservation>();
    }

   
    private void PatchMap<TPatch, TEntity>()
    {
        CreateMap<TPatch, TEntity>()
            .ForAllMembers(o => o.Condition((src, dest, srcMember) => srcMember != null));
    }
}
