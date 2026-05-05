using AutoMapper;
using Basket.Application.Commands;
using Basket.Application.GrpcServices;
using Basket.Application.Handlers.Commands;
using Basket.Application.Responses;
using Basket.Core.Entities;
using Basket.Core.Repositories;
using Discount.Grpc.Protos;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basket.Application.Tests.Commands
{
    public class CreateShoppingCartCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ValidCommand_CreateBasketReturnsResponse()
        {
            //AAA

            //1 Arrange
            var moqRepository = new Mock<IBasketRepository>();
            var moqDiscountService = new Mock<DiscountGrpcService>();
            var moqMapper = new Mock<IMapper>();

            var items = new List<ShoppingCartItem>()
            {
                new ShoppingCartItem
                {
                    ProductName="iphone",
                    Price=1000
                }
            };
            var userName = "AhmedSaleh";
            var command = new CreateShoppingCartCommand(userName, items);
            var coupon = new CouponModel()
            {
                Amount = 100,
            };

            moqDiscountService.Setup(s => s.GetDiscount("iphone"))
                .ReturnsAsync(coupon);
            moqRepository.Setup(r => r.UpdateBasket(It.IsAny<ShoppingCart>()))
                .ReturnsAsync((ShoppingCart cart) => cart);

            var expectedResponse = new ShoppingCartResponse
            {
                UserName = userName,
                Items = items
            };
            moqMapper
                .Setup(m => m.Map<ShoppingCartResponse>(It.IsAny<ShoppingCart>()))
                .Returns(expectedResponse);

            var handler = new CreateShoppingCartCommandHandler
                (
                    moqMapper.Object,
                    moqRepository.Object,
                    moqDiscountService.Object
                );

            // act 
            var result = await handler.Handle(command, new CancellationToken());

            //assert
            Assert.NotNull(result);
            Assert.Equal(userName, result.UserName);
            Assert.Equal(900, items.First().Price);

            moqDiscountService.Verify(s => s.GetDiscount("iphone"), Times.Once());
            moqRepository
                .Verify(r => r.UpdateBasket
                (It.Is<ShoppingCart>
                                (
                                 c => c.UserName == "AhmedSaleh" &&
                                 c.Items.First().Price == 900
                                )
                )
            , Times.Once());
            moqMapper.Verify(m => m.Map<ShoppingCartResponse>(It.IsAny<ShoppingCart>())
            , Times.Once());

        }
    }
}
