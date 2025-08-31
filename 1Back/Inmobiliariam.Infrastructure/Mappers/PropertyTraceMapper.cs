using Inmobiliariam.Domain.Entities;
using Inmobiliariam.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inmobiliariam.Infrastructure.Mappers
{
    public static class PropertyTraceMapper
    {
        public static PropertyTraceModel ToDocument(this PropertyTrace prop)
        {
            return new PropertyTraceModel
            {
                IdPropertyTrace = prop.IdPropertyTrace.ToString(),
                PropertyId = prop.PropertyId,
                Name = prop.Name,
                Value = prop.Value,
                Tax = prop.Tax, 
                DateSale = prop.DateSale
            };
        }

        public static PropertyTrace ToDomain(this PropertyTraceModel doc)
        {
            return new PropertyTrace
            {
                IdPropertyTrace = Guid.Parse(doc.IdPropertyTrace),
                PropertyId = doc.PropertyId,
                Name = doc.Name,
                Value = doc.Value,
                Tax = doc.Tax,
                DateSale = doc.DateSale
            };
        }
    }
}
