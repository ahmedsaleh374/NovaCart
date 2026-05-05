using Basket.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basket.Core.Tests.Entities
{
    public class ShoppingCartTests
    {
        [Fact]
        public void ShoppingCart_List_isNotNull() 
        {
            var cart = new ShoppingCart();  

            Assert.NotNull(cart.Items);
        }

        [Fact]
        public void ShoppingCart_DefaultConstructure_Initialized()
        {
            var cart = new ShoppingCart();

            Assert.NotNull(cart);
        }

        [Fact]
        public void ShoppingCart_ParametraizedConstructure_Initialized()
        {
            var user = "saleh";
            var cart = new ShoppingCart(user);

            Assert.Equal(user, cart.UserName);
            Assert.NotNull(cart);
        }

        [Fact]
        public void ShoppingCart_Items_CanAdded()
        {
            //AAA Pattern 

            //arrange
            var user = "saleh";
            var cart = new ShoppingCart(user);
            var item = new ShoppingCartItem() 
            {
                Price = 300,
                ProductId ="1",
                ProductName ="p1",
                Quantity = 1,
                ImageFile=""
            };


            //act
            cart.Items.Add(item);

            //assert
            Assert.Single(cart.Items);
            Assert.Equal(item,cart.Items[0]);
        }

        [Fact]
        public void ShoppingCart_Items_ShouldNotShare()
        {
            //AAA Pattern 

            //arrange
            var cart1 = new ShoppingCart("user1");
            var cart2 = new ShoppingCart("user2");

            var item = new ShoppingCartItem()
            {
                Price = 300,
                ProductId = "1",
                ProductName = "p1",
                Quantity = 1,
                ImageFile = ""
            };


            //act
            cart1.Items.Add(item);

            //assert
            Assert.Single(cart1.Items);
            Assert.Empty(cart2.Items);
        }
    }
}
