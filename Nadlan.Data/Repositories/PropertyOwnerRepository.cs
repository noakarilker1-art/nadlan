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
    public class PropertyOwnerRepository : IPropertyOwnerRepository
    {
        private readonly DataContext _context;

        public PropertyOwnerRepository(DataContext context)
        {
            _context = context;
        }
        public async Task<List<PropertyOwner>> GetAllAsync()
        {
            return await _context.Properties.Include(a=>a.Assets).ToListAsync();
        }
        public async Task<PropertyOwner> GetByIdAsync(int id)
        {
            return await _context.Properties.FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task CreateAsync(PropertyOwner value)
        {
           await _context.Properties.AddAsync(value);
        }

        public async Task UpdateAsync(int id, PropertyOwner value)
        {
            PropertyOwner PropertyOwnerToUpdate = await _context.Properties.FirstOrDefaultAsync(a => a.Id == id);
            if (PropertyOwnerToUpdate != null)
            {
                PropertyOwnerToUpdate.Name = value.Name;
                PropertyOwnerToUpdate.PhoneNumber = value.PhoneNumber;
                PropertyOwnerToUpdate.Email = value.Email;
            }
            else
            {
                return;
            }
        }

        public async Task DeleteAsync(int id)
        {
            PropertyOwner PropertyOwnerToRemove = await _context.Properties.FirstOrDefaultAsync(a => a.Id == id);
            if (PropertyOwnerToRemove != null)
            {
                _context.Properties.Remove(PropertyOwnerToRemove);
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
