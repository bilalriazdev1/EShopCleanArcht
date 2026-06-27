using EShop.Domain.Entities.Products;

namespace EShop.Domain.Entities.Orders
{
    public class OrderItems : BaseEntity
    {
        public Guid OrderId { get; set; }
        public Order Order { get; set; }
        public Guid ProductId { get; set; }
        public Product Product { get; set; }
        public int Qty { get; set; }
        public decimal Price { get; set; }
    }
}