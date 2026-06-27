using EShop.Application.Products.Dtos;
using MediatR;
using System.Collections.Generic;

namespace EShop.Application.Products.Queries.GetProducts
{
    public class GetProductsQuery : IRequest<List<ProductDto>>
    {
    }
}
