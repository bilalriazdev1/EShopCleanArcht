using EShop.Application.Interfaces.GenericRepository;
using EShop.Application.Interfaces.UnitOfWork;
using EShop.Domain.Entities.Orders;
using MediatR;

namespace EShop.Application.Orders.Commands.UpdateOrder
{
    public class UpdateOrderCommandHandler : IRequestHandler<UpdateOrderCommand, Unit>
    {
        private readonly IGenericRepository<Order> _orderRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateOrderCommandHandler(IGenericRepository<Order> orderRepository, IUnitOfWork unitOfWork)
        {
            _orderRepository = orderRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Unit> Handle(UpdateOrderCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var order = await _orderRepository.GetByIdAsync(request.Id);
            if (order == null)
            {
                throw new KeyNotFoundException($"Order with Id {request.Id} not found.");
            }

            order.RefNo = request.RefNo;
            order.OrderDate = request.OrderDate;
            order.Notes = request.Notes;
            order.CustomerId = request.CustomerId;
            order.IsPaid = request.IsPaid;

            _orderRepository.Update(order);
            await _unitOfWork.SaveChangesAsync();

            return Unit.Value;
        }
    }
}
