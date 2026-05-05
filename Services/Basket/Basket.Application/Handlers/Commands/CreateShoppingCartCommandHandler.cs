using AutoMapper;
using Basket.Application.Commands;
using Basket.Application.GrpcServices;
using Basket.Application.Responses;
using Basket.Core.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basket.Application.Handlers.Commands
{
    public class CreateShoppingCartCommandHandler(IMapper mapper, IBasketRepository basketRepository,DiscountGrpcService discountGrpcService)
        : IRequestHandler<CreateShoppingCartCommand, ShoppingCartResponse>
    {
        public async Task<ShoppingCartResponse> Handle(CreateShoppingCartCommand request, CancellationToken cancellationToken)
        {
            // todo will implemantaion discount 
            foreach (var item in request.Items) 
            {
                var coupon = await discountGrpcService.GetDiscount(item.ProductName);
                if (coupon is not null) 
                {
                    item.Price -= coupon.Amount;
                }
            }
            var shoppingCart = await basketRepository.UpdateBasket(new Core.Entities.ShoppingCart 
            {
                UserName = request.UserName,
                Items = request.Items,
            });

            var shoppingCartResponse = mapper.Map<ShoppingCartResponse>(shoppingCart);
            return shoppingCartResponse;
        }
    }
}
