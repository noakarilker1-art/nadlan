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
    public class PropertyOwnerService : IPropertyOwnerServices
    {
        private readonly IPropertyOwnerRepository _PropertyOwnerRepository;

        public PropertyOwnerService(IPropertyOwnerRepository PropertyOwnerRepository)
        {
            _PropertyOwnerRepository = PropertyOwnerRepository;
        }

        public async Task<List<PropertyOwner>> GetAllAsync()
        {
            return await _PropertyOwnerRepository.GetAllAsync();
        }

        public async Task<PropertyOwner> GetByIdAsync(int id)
        {
            return await _PropertyOwnerRepository.GetByIdAsync(id);
        }

        public async Task CreateAsync(PropertyOwner value)
        {
            await _PropertyOwnerRepository.CreateAsync(value);
            await _PropertyOwnerRepository.SaveAsync();
        }

        public async Task UpdateAsync(int id, PropertyOwner value)
        {
            await _PropertyOwnerRepository.UpdateAsync(id, value);
            await _PropertyOwnerRepository.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _PropertyOwnerRepository.DeleteAsync(id);
            await _PropertyOwnerRepository.SaveAsync();
        }

         
    }
}
