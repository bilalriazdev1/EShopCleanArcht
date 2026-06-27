using EShop.Application.Products.Dtos;
using MediatR;
using System;

namespace EShop.Application.Products.Queries.GetProductById
{
    public class GetProductByIdQuery : IRequest<ProductDto>
    {
        public Guid Id { get; set; }
    }
}
