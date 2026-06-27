using System;
using System.Collections.Generic;
using System.Text;
using EShop.Domain.Entities.Orders;

namespace EShop.Domain.Entities.Payments
{
    public class Payment : BaseEntity
    {
        public Guid OrderId { get; set; }
        public Order Order { get; set; }
        public decimal PaidAmount { get; set; }
    }
}
