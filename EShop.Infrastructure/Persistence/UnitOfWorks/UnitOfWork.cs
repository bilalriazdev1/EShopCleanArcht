using EShop.Infrastructure.Persistence.AppDbContexts;
using System;
using EShop.Application.Interfaces.UnitOfWork;
using EShop.Application.Interfaces.GenericRepository;
using EShop.Infrastructure.Persistence.Repositories.Generic;
using EShop.Domain.Entities.Customers;
using EShop.Domain.Entities.Orders;
using EShop.Domain.Entities.Payments;
using EShop.Domain.Entities.Products;

namespace EShop.Infrastructure.Persistence.UnitOfWorks
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IGenericRepository<Customer> Customers { get; }
        public IGenericRepository<Order> Orders { get; }
        public IGenericRepository<OrderItems> OrderItems { get; }
        public IGenericRepository<Payment> Payments { get; }
        public IGenericRepository<Product> Products { get; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));

            Customers = new GenericRepository<Customer>(_context);
            Orders = new GenericRepository<Order>(_context);
            OrderItems = new GenericRepository<OrderItems>(_context);
            Payments = new GenericRepository<Payment>(_context);
            Products = new GenericRepository<Product>(_context);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }        
    }
}