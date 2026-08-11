using Nadlan.Core.Repositories;
using Nadlan.Core.Services;
using ProjectNoaNadlan;
using ProjectNoaNadlan.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nadlan.Service
{
    public class BrokerService : IBrokerServices
    {
        private readonly IBrokerRepository _BrokerRepository;

        public BrokerService(IBrokerRepository BrokerRepository)
        {
            _BrokerRepository = BrokerRepository;
        }

        public async Task<List<Broker>> GetAllAsync()
        {
            return await _BrokerRepository.GetAllAsync();
        }

        public async Task<Broker> GetByIdAsync(int id)
        {
            return await _BrokerRepository.GetByIdAsync(id);
        }

        public async Task CreateAsync(Broker value)
        {
            await _BrokerRepository.CreateAsync(value);
            await _BrokerRepository.SaveAsync();
        }

        public async Task UpdateAsync(int id, Broker value)
        {
            await _BrokerRepository.UpdateAsync(id, value);
            await _BrokerRepository.SaveAsync();
        }


        public async Task DeleteAsync(int id)
        {
            await _BrokerRepository.DeleteAsync(id);
            await _BrokerRepository.SaveAsync();
        }
    }
}
