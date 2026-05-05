using Catalog.Core.Entities;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;

namespace Catalog.Infrastruture.Data.Contexts
{
    public class CatalogContext : ICatalogContext
    {
        public IMongoCollection<Product> Products
        {
            get;
        }

        public IMongoCollection<ProductBrand> Brands
        {
            get;
        }

        public IMongoCollection<ProductType> Types
        {
            get;
        }

        public CatalogContext(IConfiguration configuration)
        {
            var client = new MongoClient(configuration["DatabaseSetting:ConnectionString"]);
            var database = client.GetDatabase(configuration["DatabaseSetting:DatabaseName"]);

            Products = database.GetCollection<Product>(configuration["DatabaseSetting:ProductsCollection"]);
            Brands = database.GetCollection<ProductBrand>(configuration["DatabaseSetting:BrandsCollection"]);
            Types = database.GetCollection<ProductType>(configuration["DatabaseSetting:TypesCollection"]);

            _ = CatalogContextSeed.SeedDataAsync(Products);
            _ = BrandContextSeed.SeedDataAsync(Brands);
            _ = TypeContextSeed.SeedDataAsync(Types);
        }
    }
}
