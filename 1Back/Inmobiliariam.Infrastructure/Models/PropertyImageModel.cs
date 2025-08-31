using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Inmobiliariam.Domain.Entities;

namespace Inmobiliariam.Infrastructure.Models
{
    public class PropertyImageModel
    {
        [BsonId]        
        public string IdPropertyImage { get; set; } = default!;
                
        [BsonElement("propertyId")]
        public string propertyId { get; set; } = default!;

        [BsonElement("file")]
        public string File { get; set; } = default!;

        [BsonElement("enabled")]
        public bool Enabled { get; set; }
    }
}