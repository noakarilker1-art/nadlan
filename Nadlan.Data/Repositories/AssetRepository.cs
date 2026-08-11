using Microsoft.EntityFrameworkCore;
using Nadlan.Core.Repositories;
using ProjectNoaNadlan;
using ProjectNoaNadlan.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nadlan.Data.Repositories
{
    public class AssetRepository : IAssetRepository
    {
        private readonly DataContext _context;
        public AssetRepository(DataContext context)
        {
            _context = context;
        }
        public async Task<List<Asset>> GetAllAsync()
        {
            return await _context.Assets.Include(a => a.Broker).Include(a => a.PropertyOwner).ToListAsync();
        }
        public async Task<Asset> GetByIdAsync(int id)
        {
            return await _context.Assets.FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task CreateAsync(Asset value)
        {
            await _context.Assets.AddAsync(value);
        }

        public async Task UpdateAsync(int id, Asset value)
        {
            Asset assetToUpdate = await _context.Assets.FirstOrDefaultAsync(a => a.Id == id);
            if (assetToUpdate != null)
            {
                assetToUpdate.Address = value.Address;
                assetToUpdate.Price = value.Price;
                assetToUpdate.Size = value.Size;
                assetToUpdate.SizBedrooms = value.SizBedrooms;
                assetToUpdate.Bathrooms = value.Bathrooms;
                assetToUpdate.Bedrooms = value.Bedrooms;
                assetToUpdate.PropertyType = value.PropertyType;
                assetToUpdate.ListingDate = value.ListingDate;
                assetToUpdate.Status = value.Status;
                assetToUpdate.Description = value.Description;
            }
            else
            {
                return;
            }
        }

        public async Task DeleteAsync(int id)
        {
            Asset assetToRemove = await _context.Assets.FirstOrDefaultAsync(a => a.Id == id);
            if (assetToRemove != null)
            {
                _context.Assets.Remove(assetToRemove);
            }
            else
            {
                return;
            }
        }
        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

    }
}
