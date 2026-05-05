

using Basket.Core.Entities;

namespace Basket.Application.Responses
{
    public class ShoppingCartResponse
    {
        public string UserName { get; set; }

        #region GPT WAY    
        // best practices for mapping inner entity 
        //public List<ShoppingCartItemResponse> Items { get; set; } = new List<ShoppingCartItemResponse>(); 
        #endregion
        public List<ShoppingCartItem> Items { get; set; } /*= new List<ShoppingCartItem>();*/ 



        public ShoppingCartResponse() { }
        public ShoppingCartResponse(string userName)
        {
            UserName = userName;
        }

        public decimal TotalPrice
        {
            get
            {
                decimal totalPrice = 0;
                foreach (var item in Items)
                {
                    totalPrice +=  item.Price * item.Quantity;
                }
                return totalPrice;
            }
        }
    }
}
