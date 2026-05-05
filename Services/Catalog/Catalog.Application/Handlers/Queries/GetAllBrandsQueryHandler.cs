using AutoMapper;
using Catalog.Application.Queries;
using Catalog.Application.Responses;
using Catalog.Core.Entities;
using Catalog.Core.Repositories;
using MediatR;

namespace Catalog.Application.Handlers.Queries
{
    public class GetAllBrandsQueryHandler(IMapper mapper, IBrandRepository brandRepository)
        : IRequestHandler<GetAllBrandsQuery, IList<BrandResponseDto>>
    {
        public async Task<IList<BrandResponseDto>> Handle(GetAllBrandsQuery request, CancellationToken cancellationToken)
        {
            var brandList = await brandRepository.GetAllBrands();
            var brandResponseList = mapper.Map<IList<ProductBrand>, IList<BrandResponseDto>>(brandList.ToList());
            return brandResponseList;


            #region RouteAcademy better version 
            //var brands = await brandRepository.GetAllBrands();
            //var brandsDto = mapper.Map<IList<BrandResponseDto>>(brands);
            //return brandsDto; 
            #endregion
        }
    }
}
