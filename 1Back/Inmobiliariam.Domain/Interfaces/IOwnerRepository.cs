using Inmobiliariam.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inmobiliariam.Domain.Interfaces
{
    public interface IOwnerRepository 
    {
        Task<IEnumerable<Owner>> GetAllOwner();
        Task AddOwner(Owner owner);
    }
}
