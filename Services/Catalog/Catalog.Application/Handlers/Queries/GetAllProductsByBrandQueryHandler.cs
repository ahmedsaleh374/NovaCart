using AutoMapper;
using Catalog.Application.Queries;
using Catalog.Application.Responses;
using Catalog.Core.Repositories;
using MediatR;

namespace Catalog.Application.Handlers.Queries
{
    public class GetAllProductsByBrandQueryHandler(IMapper mapper, IProductRepository productRepository)
        : IRequestHandler<GetAllProductsByBrandQuery, IList<ProductResponseDto>>
    {
        public async Task<IList<ProductResponseDto>> Handle(GetAllProductsByBrandQuery request, CancellationToken cancellationToken)
        {
            var productList = await productRepository.GetAllProductsByBrand(request.BrandName);
            var productResponseList = mapper.Map<IList<ProductResponseDto>>(productList);
            return productResponseList;
        }
    }
}
