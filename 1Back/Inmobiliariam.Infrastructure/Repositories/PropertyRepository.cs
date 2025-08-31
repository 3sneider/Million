using Inmobiliariam.Domain.Entities;
using Inmobiliariam.Domain.Interfaces;
using Inmobiliariam.Infrastructure.Mappers;
using Inmobiliariam.Infrastructure.Models;
using MongoDB.Driver;

namespace Inmobiliariam.Infrastructure.Repositories
{
    public class PropertyRepository : MongoRepository<PropertyModel, Guid>, IPropertyRepository
    {
        public PropertyRepository(IMongoDatabase database) 
            : base(database, "Properties")
        {
            
        }

        public async Task<string> AddProperty(Property property)
        {
            PropertyModel propertyM = property.ToDocument();
            await this.AddAsync(propertyM);
            return propertyM.IdProperty.ToString();
        }

        public async Task<Property> GetPropertyById(string id)
        {
            Guid idg = Guid.Parse(id);
            var result = await this.GetByIdAsync(idg);
            return result.ToDomain();
        }

        public async Task<IEnumerable<Property>> GetPropertiesAsync(string? name, string? address, decimal? minPrice, decimal? maxPrice)
        {
            var returnData = new List<Property>();

            var filterBuilder = Builders<PropertyModel>.Filter;
            var filters = new List<FilterDefinition<PropertyModel>>();

            if (!string.IsNullOrEmpty(name))
                filters.Add(filterBuilder.Eq(p => p.Name, name));

            if (!string.IsNullOrEmpty(address))
                filters.Add(filterBuilder.Eq(p => p.Address, address));

            if (minPrice.HasValue)
                filters.Add(filterBuilder.Gte(p => p.Price, minPrice.Value));

            if (maxPrice.HasValue)
                filters.Add(filterBuilder.Lte(p => p.Price, maxPrice.Value));
                        
            var filter = filters.Count > 0
                ? filterBuilder.And(filters)
                : filterBuilder.Empty;

            var collectionResult = await _collection.Find(filter).ToListAsync();

            returnData = collectionResult.Select(property => property.ToDomain()).ToList();

            return returnData;

        }
    }
}
