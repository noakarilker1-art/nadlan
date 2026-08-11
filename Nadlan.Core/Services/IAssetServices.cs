using ProjectNoaNadlan;
using ProjectNoaNadlan.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nadlan.Core.Services
{
    public interface IAssetServices
    {
        public Task<List<Asset>> GetAllAsync();
        public Task<Asset> GetByIdAsync(int id);
        public Task CreateAsync(Asset value);
        public Task UpdateAsync(int id, Asset value);
        public Task DeleteAsync(int id);
    }
}
