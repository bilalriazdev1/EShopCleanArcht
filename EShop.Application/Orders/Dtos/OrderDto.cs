namespace EShop.Application.Orders.Dtos
{
    public class OrderDto
    {
        public Guid Id { get; set; }
        public string RefNo { get; set; }
        public DateTime OrderDate { get; set; }
        public string Notes { get; set; }
        public Guid CustomerId { get; set; }
        public bool IsPaid { get; set; }
    }
}
