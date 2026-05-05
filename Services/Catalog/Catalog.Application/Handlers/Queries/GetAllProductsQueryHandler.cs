using AutoMapper;
using Catalog.Application.Queries;
using Catalog.Application.Responses;
using Catalog.Core.Repositories;
using MediatR;

namespace Catalog.Application.Handlers.Queries
{
    public class GetAllProductsQueryHandler(IMapper mapper, IProductRepository productRepository)
        : IRequestHandler<GetAllProductsQuery, IList<ProductResponseDto>>
    {
        public async Task<IList<ProductResponseDto>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
        {
            var productList = await productRepository.GetAllProducts();
            var productResponseList = mapper.Map<IList<ProductResponseDto>>(productList);
            return productResponseList;
            //var productResponseList = mapper.Map<IList<Product>, IList<ProductResponseDto>>(productList.ToList());
        }
    }
}
