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
    public class AssetService : IAssetServices
    {
        private readonly IAssetRepository _assetRepository;

        public AssetService(IAssetRepository assetRepository)
        {
            _assetRepository = assetRepository;
        }

        public async Task<List<Asset>> GetAllAsync() 
        { 
            return await _assetRepository.GetAllAsync();
        }

        public async Task<Asset> GetByIdAsync(int id)
        {
            return await _assetRepository.GetByIdAsync(id);
        }

        public async Task CreateAsync(Asset value)
        {
            await _assetRepository.CreateAsync(value);
            await _assetRepository.SaveAsync();
        }
        public async Task UpdateAsync(int id, Asset value)
        {
           await _assetRepository.UpdateAsync(id, value);
            await _assetRepository.SaveAsync();
        }
        public async Task DeleteAsync(int id)
        {
           await _assetRepository.DeleteAsync(id);
           await _assetRepository.SaveAsync();
        }
    }
}
