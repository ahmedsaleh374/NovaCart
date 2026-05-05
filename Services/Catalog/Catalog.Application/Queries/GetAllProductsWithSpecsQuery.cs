using Catalog.Application.Responses;
using Catalog.Core.Specs;
using MediatR;

namespace Catalog.Application.Queries
{
    public class GetAllProductsWithSpecsQuery : IRequest<Pagination<ProductResponseDto>>
    {
        public CatalogSpecParams Spec { get; set; }

        public GetAllProductsWithSpecsQuery(CatalogSpecParams spec)
        {
            Spec = spec;
        }
    }
}
