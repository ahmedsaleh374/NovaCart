using Basket.Core.Entities;
using Basket.Core.Repositories;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;


namespace Basket.Infrastructure.Repositories
{
    public class BasketRepository : IBasketRepository
    {

        private readonly IDistributedCache _redisCache;

        public BasketRepository(IDistributedCache redisCache)
        {
            _redisCache = redisCache;
        }
        public async Task<ShoppingCart> GetBasket(string userName)
        {
            userName = userName.Trim().ToLower();  // normalize
            var basket = await _redisCache.GetStringAsync(userName);
            if (string.IsNullOrEmpty(basket))
            {
                return null;
            }

            return JsonConvert.DeserializeObject<ShoppingCart>(basket);
        }

        public async Task<ShoppingCart> UpdateBasket(ShoppingCart cart)
        {
            await _redisCache.SetStringAsync(
                                    cart.UserName,
                                    JsonConvert.SerializeObject(cart));

            return cart;
        }

        public async Task<bool> DeleteBasket(string userName)
        {
            userName = userName.Trim().ToLower();  // normalize
            var basket = await _redisCache.GetStringAsync(userName);
            if (!string.IsNullOrEmpty(basket))
            {
                await _redisCache.RemoveAsync(userName);
                return true;
            }
            return false;
        }
    }
    #region my verison  
    //public class BasketRepository(IDistributedCache redisCache) : IBasketRepository
    //{
    //    public async Task<ShoppingCart> GetBasket(string userName)
    //    {
    //        var basket = await redisCache.GetStringAsync(userName);
    //        if (string.IsNullOrEmpty(basket))
    //        {
    //            return null;
    //        }
    //        return JsonConvert.DeserializeObject<ShoppingCart>(basket);
    //    }

    //    public async Task<ShoppingCart> UpdateBasket(ShoppingCart cart)
    //    {
    //        var basket = await redisCache.GetStringAsync(cart.UserName);
    //        if (basket is not null)
    //        {
    //            return await GetBasket(cart.UserName);
    //        }
    //        else
    //        {
    //            await redisCache.SetStringAsync(cart.UserName, JsonConvert.SerializeObject(cart));
    //            return await GetBasket(cart.UserName);

    //        }
    //    }

    //    public async Task DeleteBasket(string userName)
    //    {
    //        var basket = await redisCache.GetStringAsync(userName);
    //        if (basket is not null)
    //        {
    //            await redisCache.RemoveAsync(basket);
    //        }
    //        else
    //        {
    //            Console.WriteLine("Not found");
    //        }
    //    }

    //} 
    #endregion
}
