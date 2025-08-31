using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Inmobiliariam.Domain.Entities;

namespace Inmobiliariam.Infrastructure.Models
{
    public class PropertyModel
    {
        [BsonId]
        public string IdProperty { get; set; } = default!;

        [BsonElement("name")]
        public string Name { get; set; } = default!;

        [BsonElement("address")]
        public string Address { get; set; } = default!;

        [BsonRepresentation(BsonType.Decimal128)]
        public decimal Price { get; set; }

        [BsonElement("codeInternal")]
        public string CodeInternal { get; set; } = default!;

        [BsonElement("year")]
        public int Year { get; set; }
                
        [BsonElement("ownerId")]
        public string OwnerId { get; set; } = default!;
       
    }
}