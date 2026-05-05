using AutoMapper;
using Catalog.Application.Queries;
using Catalog.Application.Responses;
using Catalog.Core.Entities;
using Catalog.Core.Repositories;
using MediatR;

namespace Catalog.Application.Handlers.Queries
{
    public class GetAllTypesQueryHandler(IMapper mapper, ITypeRepository typeRepository)
        : IRequestHandler<GetAllTypesQuery, IList<TypeResponseDto>>
    {
        public async Task<IList<TypeResponseDto>> Handle(GetAllTypesQuery request, CancellationToken cancellationToken)
        {
            var typeList = await typeRepository.GetAllTypes();
            var typeResponseList = mapper.Map<IList<ProductType>, IList<TypeResponseDto>>(typeList.ToList());
            return typeResponseList;

            #region Better version 
            //var types = await typeRepository.GetAllTypes();
            //var typesDto= mapper.Map<IList<TypeResponseDto>>(types);
            //return typesDto;
            #endregion
        }
    }
}
