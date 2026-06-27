using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace EShop.Application.Customers.Commands.DeleteCustomer
{
    public class DeleteCustomerCommand : IRequest<Unit>
    {
        public Guid Id { get; set; }
    }
}
