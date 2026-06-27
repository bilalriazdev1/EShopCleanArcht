using EShop.Application.Orders.Dtos;
using MediatR;

namespace EShop.Application.Orders.Queries.GetOrderById
{
    public class GetOrderByIdQuery : IRequest<OrderDto>
    {
        public Guid Id { get; set; }
    }
}
