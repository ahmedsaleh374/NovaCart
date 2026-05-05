using MongoDB.Bson.Serialization.Attributes;

namespace Catalog.Application.Responses
{
    public class BrandResponseDto
    {
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string Id { get; set; }
        public string Name { get; set; }
    }
}
