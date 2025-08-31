using Inmobiliariam.Domain.Entities;
using Inmobiliariam.Domain.Interfaces;
using Inmobiliariam.Infrastructure.Mappers;
using Inmobiliariam.Infrastructure.Models;
using MongoDB.Driver;

namespace Inmobiliariam.Infrastructure.Repositories
{
    public class PropertyImageRepository : MongoRepository<PropertyImageModel, Guid>, IPropertyImageRepository
    {
        public PropertyImageRepository(IMongoDatabase database) 
            : base(database, "PropertyImages")
        {
            
        }

        public async Task<string> AddPropertyImage(PropertyImage propertyImage)
        {
            PropertyImageModel propertyImageM = propertyImage.ToDocument();
            await this.AddAsync(propertyImageM);
            return propertyImageM.IdPropertyImage.ToString();
        }

        public async Task<PropertyImage?> GetByIdPropertyImage(Guid id)
        {            
            var result = await this.GetByIdAsync(id);

            if (result == null)
                return null;
            
            return result.ToDomain();
        }

        public async Task<PropertyImage> GetPropertyImageByPropertyAsync(string idProperty)
        {
            var filterBuilder = Builders<PropertyImageModel>.Filter;                        
            var filter = filterBuilder.Eq(p => p.propertyId, idProperty);

            var collectionResult = await _collection.Find(filter).FirstOrDefaultAsync();

            return collectionResult?.ToDomain();
        }

    }
}
