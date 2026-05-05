using AutoMapper;
using Basket.Application.Handlers.Queries;
using Basket.Application.Mappers;
using Basket.Application.Queries;
using Basket.Core.Entities;
using Basket.Core.Repositories;
using Moq;

namespace Basket.Application.Tests.Queries
{
    public class GetBasketByUserNameQueryHandlerTests
    {
        [Fact]
        public async Task Handle_WhenBasketExists_ReturnsBasket()
        {
            //AAA

            //arrange 
            var moqRepository = new Mock<IBasketRepository>();

            var userName = "Ahmed Saleh";

            var basket = new ShoppingCart(userName);

            moqRepository.Setup(r => r.GetBasket(userName)).ReturnsAsync(basket);


            var mapperConfig = new MapperConfiguration(cfg => 
            {
                cfg.AddProfile<BasketMappingProfile>();
            });
            var mapper = mapperConfig.CreateMapper();

            var handler = new GetBasketByUserNameQueryHandler(mapper, moqRepository.Object);

            //act 
            var result = await handler
                .Handle(new GetBasketByUserNameQuery(userName),new CancellationToken());

            //assert 
            Assert.NotNull(result);
        }

        [Fact]
        public async Task Handle_WhenBasketDoesNotExists_ReturnsNull()
        {
            //AAA

            //arrange 
            var moqRepository = new Mock<IBasketRepository>();

            moqRepository.Setup(r => r.GetBasket(It.IsAny<string>()))
                .ReturnsAsync((ShoppingCart)null);


            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<BasketMappingProfile>();
            });
            var mapper = mapperConfig.CreateMapper();

            var handler = new GetBasketByUserNameQueryHandler(mapper, moqRepository.Object);

            //act 
            var result = await handler
                .Handle(new GetBasketByUserNameQuery("Unkown"), new CancellationToken());

            //assert 
            Assert.Null(result);
        }
    }
}
