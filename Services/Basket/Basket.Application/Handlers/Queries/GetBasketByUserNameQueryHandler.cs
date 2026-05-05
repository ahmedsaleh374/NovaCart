using AutoMapper;
using Basket.Application.Queries;
using Basket.Application.Responses;
using Basket.Core.Repositories;
using MediatR;

namespace Basket.Application.Handlers.Queries
{
    public class GetBasketByUserNameQueryHandler(IMapper mapper, IBasketRepository basketRepository)
        : IRequestHandler<GetBasketByUserNameQuery, ShoppingCartResponse>
    {
        public async Task<ShoppingCartResponse> Handle(GetBasketByUserNameQuery request, CancellationToken cancellationToken)
        {
            var ShoppingCart = await basketRepository.GetBasket(request.UserName);
            var ShoppingCartResponse = mapper.Map<ShoppingCartResponse>(ShoppingCart);
            return ShoppingCartResponse;
        }
    }
}
