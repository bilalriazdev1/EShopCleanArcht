using EShop.Domain.Entities.Payments;
using EShop.Domain.Entities.Customers;

namespace EShop.Domain.Entities.Orders
{
    public class Order : BaseEntity
    {
        public string RefNo { get; set; }
        public DateTime OrderDate { get; set; }
        public string Notes { get; set; }
        public Guid CustomerId { get; set; }
        public Customer Customer { get; set; }
        public bool IsPaid { get; set; }

        public ICollection<OrderItems> OrderItems { get; set; }
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
