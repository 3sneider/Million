using Inmobiliariam.Domain.Entities;
using Inmobiliariam.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inmobiliariam.Infrastructure.Mappers
{
    public static class PropertyMapper
    {
        public static PropertyModel ToDocument(this Property prop)
        {
            return new PropertyModel
            {
                IdProperty = prop.IdProperty.ToString(),
                Name = prop.Name,
                Address = prop.Address,
                Price = prop.Price,
                Year = prop.Year,
                CodeInternal = prop.CodeInternal,
                OwnerId = prop.OwnerId
            };
        }

        public static Property ToDomain(this PropertyModel doc)
        {
            return new Property
            {
                IdProperty = Guid.Parse(doc.IdProperty),
                Name = doc.Name,
                Address = doc.Address,
                CodeInternal= doc.CodeInternal,
                Price = doc.Price,
                Year = doc.Year,
                OwnerId = doc.OwnerId
            };
        }
    }
}
