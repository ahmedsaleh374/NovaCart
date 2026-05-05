using Dapper;
using Discount.Core.Entities;
using Discount.Core.Repositories;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Discount.Infrastructure.Repositories
{
    public class DiscountRepository(IConfiguration configuration) : IDiscountRepository
    {

        public async Task<Coupon> GetDiscount(string productName)
        {
            await using var connection = new NpgsqlConnection
                (configuration.GetValue<string>("DatabaseSettings:ConnectionString"));
            var coupon = await connection.QueryFirstOrDefaultAsync<Coupon>
                ("SELECT * FROM Coupon WHERE ProductName=@ProductName", new { productName = productName });
            if (coupon == null)
            {
                return new Coupon { Amount = 0, Description = "Not Discount yet", ProductName = "No Discount" };
            }
            return coupon;
        }

         
        public async Task<bool> CreateDiscount(Coupon coupon)
        {
            await using var connection = new NpgsqlConnection
                (configuration.GetValue<string>("DatabaseSettings:ConnectionString"));
            var effect = await connection.ExecuteAsync(
                "INSERT INTO Coupon (ProductName,Description,Amount) VALUES(@ProductName, @Description, @Amount )"
                , new
                {
                    ProductName = coupon.ProductName,
                    Description = coupon.Description,
                    Amount = coupon.Amount
                });
            if (effect == 0)
            {
                return false;
            }
            return true;
        }

        public async Task<bool> UpdateDiscount(Coupon coupon)
        {
            await using var connection = new NpgsqlConnection
                (configuration.GetValue<string>("DatabaseSettings:ConnectionString"));
            var effect = await connection.ExecuteAsync(
                "UPDATE Coupon SET ProductName=@ProductName,Description=@Description,Amount=@Amount WHERE Id =@Id"
                , new
                {
                    ProductName = coupon.ProductName,
                    Description = coupon.Description,
                    Amount = coupon.Amount,
                    Id = coupon.Id
                });
            if (effect == 0)
            {
                return false;
            }
            return true;
        }

        public async Task<bool> DeleteDiscount(string productName)
        {
            await using var connection = new NpgsqlConnection
                (configuration.GetValue<string>("DatabaseSettings:ConnectionString"));
            var effect = await connection.ExecuteAsync(
                "DELETE FROM Coupon WHERE ProductName=@ProductName"
                , new
                {
                    ProductName = productName
                });
            if (effect == 0)
            {
                return false;
            }
            return true;
        }
    }
}
