using Catalog.Core.Entities;
using MongoDB.Driver;
using System.Text.Json;

namespace Catalog.Infrastruture.Data.Contexts
{
    public class CatalogContextSeed
    {
        public static async Task SeedDataAsync(IMongoCollection<Product> productCollection)
        {
            var hasProducts = await productCollection.Find(_ => true).AnyAsync();
            if (hasProducts)
            {
                return;
            }

            var filePath = Path.Combine("Data", "SeedData", "products.json");
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"seed file not exists : {filePath}");
                return;
            }

            var productData = await File.ReadAllTextAsync(filePath);
            var products = JsonSerializer.Deserialize<List<Product>>(productData);

            if (products?.Any() is true)
            {
                await productCollection.InsertManyAsync(products);
            }
        }
    }
}
