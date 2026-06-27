using System;
using System.Collections.Generic;
using System.Text;
using EShop.Domain.Entities.Orders;

namespace EShop.Domain.Entities.Products
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public ICollection<OrderItems> OrderItems { get; set; } = new List<OrderItems>();
    }
}
