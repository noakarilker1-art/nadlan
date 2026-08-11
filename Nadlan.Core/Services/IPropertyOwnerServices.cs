using ProjectNoaNadlan;
using ProjectNoaNadlan.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nadlan.Core.Services
{
    public interface IPropertyOwnerServices
    {
        public Task<List<PropertyOwner>> GetAllAsync();
        public Task<PropertyOwner> GetByIdAsync(int id);
        public Task CreateAsync(PropertyOwner value);
        public Task UpdateAsync(int id, PropertyOwner value);
        public Task DeleteAsync(int id);
    }
}
