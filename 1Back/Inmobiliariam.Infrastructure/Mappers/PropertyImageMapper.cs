using Inmobiliariam.Domain.Entities;
using Inmobiliariam.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace Inmobiliariam.Infrastructure.Mappers
{
    public static class PropertyImageMapper
    {
        public static PropertyImageModel ToDocument(this PropertyImage prop)
        {
            return new PropertyImageModel
            {
                IdPropertyImage = prop.IdPropertyImage.ToString(),
                propertyId = prop.propertyId,
                File = prop.File,
                Enabled = prop.Enabled
            };
        }

        public static PropertyImage ToDomain(this PropertyImageModel doc)
        {
            if (doc == null)
            {
                return null;

            }

            return new PropertyImage
            {
                IdPropertyImage = Guid.Parse(doc.IdPropertyImage),
                propertyId = doc.propertyId,
                File = doc.File,
                Enabled = doc.Enabled
            };
        }
    }
}
