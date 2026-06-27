using EShop.Application.Customers.Dtos;
using EShop.Application.Interfaces.GenericRepository;
using EShop.Domain.Entities.Customers;
using EShop.Application.Customers.Queries.GetCustomerById;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace EShop.Application.Customers.Queries.GetCustomerById
{
    public class GetCustomerByIdHandler 
        : IRequestHandler<GetCustomerByIdQuery, CustomerDto>
    {
        private readonly IGenericRepository<Customer> _customerRepository;

        public GetCustomerByIdHandler(IGenericRepository<Customer> customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<CustomerDto> Handle(GetCustomerByIdQuery request,CancellationToken cancellationToken)
        {
            var customer = await _customerRepository.GetByIdAsync(request.Id);

            if (customer == null)
                return null;

            return new CustomerDto
            {
                Id = customer.Id,
                Name = customer.Name,
                Address = customer.Address,
                City = customer.City,
                PostalCode = customer.PostalCode,
                Country = customer.Country,
                Phone = customer.Phone
            };
        }
    }
}