using Inmobiliariam.Domain.Entities;
using Inmobiliariam.Domain.Interfaces;
using Inmobiliariam.Infrastructure.Mappers;
using Inmobiliariam.Infrastructure.Models;
using MongoDB.Driver;

namespace Inmobiliariam.Infrastructure.Repositories
{
    public class OwnerRepository : MongoRepository<OwnerModel, Guid>, IOwnerRepository
    {        
        public OwnerRepository(IMongoDatabase database)
        : base(database, "Owners")
        {

        }

        public async Task AddOwner(Owner owner)
        {
            OwnerModel ownerM = owner.ToDocument();
            await this.AddAsync(ownerM);
        }

        public async Task<IEnumerable<Owner>> GetAllOwner()
        {
            List<Owner> ownerList = new List<Owner>();
            var result = await this.GetAllAsync();
            ownerList = result.Select(owner => owner.ToDomain()).ToList();
            return ownerList;            
        }
    }
}
