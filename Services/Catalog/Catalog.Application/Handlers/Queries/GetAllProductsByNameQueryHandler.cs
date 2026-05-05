using AutoMapper;
using Catalog.Application.Queries;
using Catalog.Application.Responses;
using Catalog.Core.Repositories;
using MediatR;

namespace Catalog.Application.Handlers.Queries
{
    public class GetAllProductsByNameQueryHandler(IMapper mapper, IProductRepository productRepository)
        : IRequestHandler<GetAllProductsByNameQuery, IList<ProductResponseDto>>
    {
        public async Task<IList<ProductResponseDto>> Handle(GetAllProductsByNameQuery request, CancellationToken cancellationToken)
        {
            var productList = await productRepository.GetAllProductsByName(request.Name);
            var productResponseList = mapper.Map<IList<ProductResponseDto>>(productList);
            return productResponseList;
        }
    }
}
