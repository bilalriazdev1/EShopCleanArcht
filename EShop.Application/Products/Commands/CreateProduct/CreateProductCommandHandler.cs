using EShop.Application.Interfaces.GenericRepository;
using EShop.Application.Interfaces.UnitOfWork;
using EShop.Domain.Entities.Products;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace EShop.Application.Products.Commands.CreateProduct
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Guid>
    {
        private readonly IGenericRepository<Product> _productRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateProductCommandHandler(IGenericRepository<Product> productRepository, IUnitOfWork unitOfWork)
        {
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var product = new Product
            {
                Name = request.Name,
                Description = request.Description
            };

            await _productRepository.AddAsync(product);
            await _unitOfWork.SaveChangesAsync();

            return product.Id;
        }
    }
}
