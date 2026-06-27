using EShop.Application.Interfaces.GenericRepository;
using EShop.Application.Interfaces.UnitOfWork;
using EShop.Domain.Entities.Orders;
using MediatR;

namespace EShop.Application.Orders.Commands.CreateOrder
{
    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Guid>
    {
        private readonly IGenericRepository<Order> _orderRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateOrderCommandHandler(IGenericRepository<Order> orderRepository, IUnitOfWork unitOfWork)
        {
            _orderRepository = orderRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var order = new Order
            {
                RefNo = request.RefNo,
                OrderDate = request.OrderDate,
                Notes = request.Notes,
                CustomerId = request.CustomerId,
                IsPaid = request.IsPaid
            };

            await _orderRepository.AddAsync(order);
            await _unitOfWork.SaveChangesAsync();

            return order.Id;
        }
    }
}
