using System;
using System.Collections.Generic;
using System.Text;
using EShop.Application.Interfaces.GenericRepository;
using EShop.Domain.Entities.Customers;
using EShop.Domain.Entities.Orders;
using EShop.Domain.Entities.Payments;
using EShop.Domain.Entities.Products;

namespace EShop.Application.Interfaces.UnitOfWork
{
    public interface IUnitOfWork
    {
        IGenericRepository<Customer> Customers { get; }
        IGenericRepository<Order> Orders { get; }
        IGenericRepository<OrderItems> OrderItems { get; }
        IGenericRepository<Payment> Payments { get; }
        IGenericRepository<Product> Products { get; }

        Task SaveChangesAsync();
    }
}
