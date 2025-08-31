using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Inmobiliariam.Domain.Entities;

namespace Inmobiliariam.Infrastructure.Models
{
    public class OwnerModel
    {
        [BsonId]           
        public string IdOwner { get; set; } = default!;

        [BsonElement("name")]
        public string Name { get; set; } = default!;

        [BsonElement("address")]
        public string Address { get; set; } = default!;

        [BsonElement("photo")]
        public string Photo { get; set; } = default!;

        [BsonElement("birthday")]
        public DateTime Birthday { get; set; }
    }
}