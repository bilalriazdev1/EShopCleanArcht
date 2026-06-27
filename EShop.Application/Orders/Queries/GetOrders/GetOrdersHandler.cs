using EShop.Application.Interfaces.UnitOfWork;
using EShop.Application.Orders.Dtos;
using MediatR;

namespace EShop.Application.Orders.Queries.GetOrders
{
    public class GetOrdersHandler : IRequestHandler<GetOrdersQuery, List<OrderDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetOrdersHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<OrderDto>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
        {
            var orders = await _unitOfWork.Orders.GetAllAsync();

            var orderDtos = new List<OrderDto>();
            foreach (var order in orders)
            {
                orderDtos.Add(new OrderDto
                {
                    Id = order.Id,
                    RefNo = order.RefNo,
                    OrderDate = order.OrderDate,
                    Notes = order.Notes,
                    CustomerId = order.CustomerId,
                    IsPaid = order.IsPaid
                });
            }

            return orderDtos;
        }
    }
}
