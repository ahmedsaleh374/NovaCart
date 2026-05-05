using AutoMapper;
using Catalog.Application.Queries;
using Catalog.Application.Responses;
using Catalog.Core.Repositories;
using Catalog.Core.Specs;
using MediatR;

namespace Catalog.Application.Handlers.Queries
{
    public class GetAllProductsWithSpecsQueryHandler(IMapper mapper, IProductRepository productRepository)
        : IRequestHandler<GetAllProductsWithSpecsQuery, Pagination<ProductResponseDto>>
    {
        public async Task<Pagination<ProductResponseDto>> Handle(GetAllProductsWithSpecsQuery request, CancellationToken cancellationToken)
        {
            var productList = await productRepository.GetAllProducts(request.Spec);
            var productResponseList = mapper.Map<Pagination<ProductResponseDto>>(productList);
            return productResponseList;
        }
    }
}
