using EShop.Application.Interfaces.UnitOfWork;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using EShop.Domain.Entities.Customers;
using EShop.Application.Interfaces.GenericRepository;

namespace EShop.Application.Customers.Commands.DeleteCustomer
{
    public class DeleteCustomerCommandHandler : IRequestHandler<DeleteCustomerCommand, Unit>
    {
        private readonly IGenericRepository<Customer> _genericRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteCustomerCommandHandler(IGenericRepository<Customer> genericRepository, IUnitOfWork unitOfWork)
        {
            _genericRepository = genericRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Unit> Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var customer = await _genericRepository.GetByIdAsync(request.Id);
            if (customer == null)
                throw new KeyNotFoundException($"Customer with Id {request.Id} not found.");
            _genericRepository.Delete(customer);
            await _unitOfWork.SaveChangesAsync();
            return Unit.Value;
        }
    }
}