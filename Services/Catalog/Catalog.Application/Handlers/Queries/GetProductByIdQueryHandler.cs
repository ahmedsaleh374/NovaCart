using AutoMapper;
using Catalog.Application.Queries;
using Catalog.Application.Responses;
using Catalog.Core.Repositories;
using MediatR;

namespace Catalog.Application.Handlers.Queries
{
    public class GetProductByIdQueryHandler(IMapper mapper, IProductRepository productRepository)
        : IRequestHandler<GetProductByIdQuery, ProductResponseDto>
    {
        public async Task<ProductResponseDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            var product = await productRepository.GetProductById(request.Id);
            var productResponse = mapper.Map<ProductResponseDto>(product);
            return productResponse;
        }
    }
}
