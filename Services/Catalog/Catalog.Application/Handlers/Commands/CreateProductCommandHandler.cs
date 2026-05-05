using AutoMapper;
using Catalog.Application.Commands;
using Catalog.Application.Responses;
using Catalog.Core.Entities;
using Catalog.Core.Repositories;
using MediatR;

namespace Catalog.Application.Handlers.Commands
{
    public class CreateProductCommandHandler(IMapper mapper, IProductRepository productRepository)
        : IRequestHandler<CreateProductCommand, ProductResponseDto>
    {
        public async Task<ProductResponseDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var productEntity = mapper.Map<Product>(request);
            var newProduct = await productRepository.CreateProduct(productEntity);
            var productResponse = mapper.Map<ProductResponseDto>(newProduct);
            return productResponse;
        }
    }
}
