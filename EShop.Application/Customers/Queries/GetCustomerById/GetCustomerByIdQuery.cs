using EShop.Application.Customers.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace EShop.Application.Customers.Queries.GetCustomerById
{
    public class GetCustomerByIdQuery : IRequest<CustomerDto>
    {
        public Guid Id { get; set; }
    }
}
