using Inmobiliariam.Domain.Entities;
using Inmobiliariam.Domain.Interfaces;
using Inmobiliariam.Infrastructure.Mappers;
using Inmobiliariam.Infrastructure.Models;
using MongoDB.Driver;

namespace Inmobiliariam.Infrastructure.Repositories
{
    public class PropertyTraceRepository : MongoRepository<PropertyTraceModel, Guid>, IPropertyTraceRepository
    {
        public PropertyTraceRepository(IMongoDatabase database) 
            : base(database, "PropertyTrace")
        {
            
        }

        public async Task AddTraceProperty(PropertyTrace propertyt)
        {
            PropertyTraceModel propertyM = propertyt.ToDocument();
            await this.AddAsync(propertyM);            
        }

        public async Task<IEnumerable<PropertyTrace>> GetTraceProperties()
        {
            List<PropertyTrace> pTraceList = new List<PropertyTrace>();
            var result = await this.GetAllAsync();
            pTraceList = result.Select(pt => pt.ToDomain()).ToList();
            return pTraceList;
        }

        public async Task<IEnumerable<PropertyTrace>> GetPropertyTraceByPropertyAsync(string idProperty)
        {
            var returnData = new List<PropertyTrace>();

            var filterBuilder = Builders<PropertyTraceModel>.Filter;
            var filters = new List<FilterDefinition<PropertyTraceModel>>();
            filters.Add(filterBuilder.Lte(p => p.PropertyId, idProperty));

            var filter = filters.Count > 0
               ? filterBuilder.And(filters)
               : filterBuilder.Empty;
            
            var collectionResult = await _collection.Find(filter).ToListAsync();

            returnData = collectionResult.Select(trace => trace.ToDomain()).ToList();

            return returnData;
        }
    }
}
