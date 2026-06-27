using MediatR;

namespace EShop.Application.Orders.Commands.CreateOrder
{
    public class CreateOrderCommand : IRequest<Guid>
    {
        public string RefNo { get; set; }
        public DateTime OrderDate { get; set; }
        public string Notes { get; set; }
        public Guid CustomerId { get; set; }
        public bool IsPaid { get; set; }
    }
}
