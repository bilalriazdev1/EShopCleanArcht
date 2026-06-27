using EShop.Application.Interfaces.GenericRepository;
using EShop.Application.Orders.Dtos;
using EShop.Domain.Entities.Orders;
using MediatR;

namespace EShop.Application.Orders.Queries.GetOrderById
{
    public class GetOrderByIdHandler : IRequestHandler<GetOrderByIdQuery, OrderDto>
    {
        private readonly IGenericRepository<Order> _orderRepository;

        public GetOrderByIdHandler(IGenericRepository<Order> orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<OrderDto> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
        {
            var order = await _orderRepository.GetByIdAsync(request.Id);

            if (order == null)
                return null;

            return new OrderDto
            {
                Id = order.Id,
                RefNo = order.RefNo,
                OrderDate = order.OrderDate,
                Notes = order.Notes,
                CustomerId = order.CustomerId,
                IsPaid = order.IsPaid
            };
        }
    }
}
