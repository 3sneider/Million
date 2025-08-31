using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Inmobiliariam.Domain.Entities;

namespace Inmobiliariam.Infrastructure.Models
{
    public class PropertyTraceModel
    {
        [BsonId]        
        public string IdPropertyTrace { get; set; } = default!;
                
        [BsonElement("propertyId")]
        public string PropertyId { get; set; } = default!;

        [BsonElement("dateSale")]
        public DateTime DateSale { get; set; }

        [BsonElement("name")]
        public string Name { get; set; } = default!;

        [BsonRepresentation(BsonType.Decimal128)]
        public decimal Value { get; set; }

        [BsonRepresentation(BsonType.Decimal128)]
        public decimal Tax { get; set; }
    }
}