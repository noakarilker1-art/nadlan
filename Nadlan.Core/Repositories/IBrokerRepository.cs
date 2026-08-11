using ProjectNoaNadlan;
using ProjectNoaNadlan.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nadlan.Core.Repositories
{
    public interface IBrokerRepository
    {
        public Task<List<Broker>> GetAllAsync();
        public Task<Broker> GetByIdAsync(int id);
        public Task CreateAsync(Broker value);
        public Task UpdateAsync(int id, Broker value);
        public Task DeleteAsync(int id);
        public Task SaveAsync();
    }
}

