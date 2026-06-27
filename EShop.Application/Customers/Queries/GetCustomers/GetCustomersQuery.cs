using EShop.Application.Customers.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace EShop.Application.Customers.Queries.GetCustomers
{
    public class GetCustomersQuery : IRequest<List<CustomerDto>>
    {

    }
}
