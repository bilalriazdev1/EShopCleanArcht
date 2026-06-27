using EShop.Application.Orders.Dtos;
using MediatR;

namespace EShop.Application.Orders.Queries.GetOrders
{
    public class GetOrdersQuery : IRequest<List<OrderDto>>
    {
    }
}
