using Inmobiliariam.Domain.Entities;
using Inmobiliariam.Infrastructure.Models;

namespace Inmobiliariam.Infrastructure.Mappers
{
    public static class OwnerMapper
    {
        public static OwnerModel ToDocument(this Owner owner)
        {
            return new OwnerModel
            {
                IdOwner = owner.IdOwner.ToString(),
                Name = owner.Name,
                Address = owner.Address,
                Photo = owner.Photo,
                Birthday = owner.Birthday
            };
        }

        public static Owner ToDomain(this OwnerModel doc)
        {
            return new Owner
            {
                IdOwner = Guid.Parse(doc.IdOwner),
                Name = doc.Name,
                Address = doc.Address,
                Photo = doc.Photo,
                Birthday = doc.Birthday
            };
        }
    }
}