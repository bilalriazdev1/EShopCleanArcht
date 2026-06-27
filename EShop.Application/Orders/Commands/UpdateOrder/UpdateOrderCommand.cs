using MediatR;

namespace EShop.Application.Orders.Commands.UpdateOrder
{
    public class UpdateOrderCommand : IRequest<Unit>
    {
        public Guid Id { get; set; }
        public string RefNo { get; set; }
        public DateTime OrderDate { get; set; }
        public string Notes { get; set; }
        public Guid CustomerId { get; set; }
        public bool IsPaid { get; set; }
    }
}
