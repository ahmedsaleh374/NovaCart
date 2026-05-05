using Basket.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basket.Core.Tests.Entities
{
    public class ShoppingCartItemTests
    {
        [Fact]
        public void ShoppingCartItem_SetProperties_CorrectValue() 
        {
            var item = new ShoppingCartItem() 
            {
                Price = 200,
                ProductId="2",
                ProductName="p2",
                Quantity = 1,
                ImageFile=""
            };

            Assert.Equal(200, item.Price);
            Assert.Equal("2", item.ProductId);
            Assert.Equal("p2", item.ProductName);
            Assert.Equal(1, item.Quantity);
            Assert.Equal("", item.ImageFile);
        }
    }
}
