using EShop.Domain.Entities.Orders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EShop.Domain.Entities.Customers
{
    public class Customer : BaseEntity
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public string Country { get; set; }
        public string Phone { get; set; }

        public ICollection<Order> Orders { get; set; }
    }
}