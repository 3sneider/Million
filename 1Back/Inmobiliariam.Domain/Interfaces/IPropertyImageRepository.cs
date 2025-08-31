using Inmobiliariam.Domain.Entities;

namespace Inmobiliariam.Domain.Interfaces
{
    public interface IPropertyImageRepository
    {       
        Task<PropertyImage?> GetByIdPropertyImage(Guid id);
        Task<string> AddPropertyImage(PropertyImage property);
        Task<PropertyImage> GetPropertyImageByPropertyAsync(string idProperty);
    }
}