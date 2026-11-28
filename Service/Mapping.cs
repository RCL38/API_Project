using System;
using System.Collections.Generic;
using System.Runtime;
using System.Text;
using AutoMapper;
using DTO;
using Entity;

namespace Service
{
    public class Mapping:Profile
    {
        public Mapping()
        {
            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<User, UserDtoRegister>().ReverseMap();
            CreateMap<UserLogIn, UserDtoLogin>().ReverseMap();

            CreateMap<Product, ProductDTOFrom>().ReverseMap();

            CreateMap<Order, OrderDTOCreate>().ReverseMap();
            CreateMap<Order, OrderDTOGet>().ReverseMap();
            CreateMap<OrderItem, OrderItemDTO>().ReverseMap();

            CreateMap<Category, CategoryDTO>().ReverseMap();

        }
    }
}
