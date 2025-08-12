using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models.OrdersModel;
using Microsoft.Extensions.Configuration;
using Shared.Orders;

namespace Services.MappingProfiles
{
    internal class OrderProfile : Profile
    {
        public OrderProfile()
        {
            CreateMap<OrderAddress, AddressDTO>().ReverseMap();

            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(d => d.ProductName,
                o => o.MapFrom(s => s.product.ProductName))
                .ForMember(d => d.PictureUrl,
                o => o.MapFrom<OrderItemPictureUrlResolver>());

            CreateMap<Order, OrderResponse>()
                .ForMember(d => d.DeliveryMethod,
                o => o.MapFrom(s => s.DeliveryMethod.ShortName))
                .ForMember(d => d.Total,
                o => o.MapFrom(s => s.DeliveryMethod.Price + s.Subtotal));

            CreateMap<DeliveryMethod, DeliveryMethodResponse>();
        }
    }

    internal class OrderItemPictureUrlResolver(IConfiguration configuration)
        : IValueResolver<OrderItem, OrderItemDto, string>
    {
        public string Resolve(OrderItem source, OrderItemDto destination, string destMember, ResolutionContext context)
             =>
               string.IsNullOrWhiteSpace(source.product.PictureUrl) ? string.Empty
                   : $"{configuration["BaseUrl"]}{source.product.PictureUrl}";   
    }
}
