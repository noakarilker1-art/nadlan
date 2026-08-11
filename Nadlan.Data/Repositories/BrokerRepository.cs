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
    public class BrokerRepository : IBrokerRepository
    {
        private readonly DataContext _context;

        public BrokerRepository(DataContext context)
        {
            _context = context;
        }
        public async Task<List<Broker>> GetAllAsync()
        {
            return await _context.Brokers.Include(a => a.Assets).ToListAsync();
        }
        public async Task<Broker> GetByIdAsync(int id)
        {
            return await _context.Brokers.FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task CreateAsync(Broker value)
        {
            await _context.Brokers.AddAsync(value);
        }

        public async Task UpdateAsync(int id, Broker value)
        {
            Broker brokerToUpdate = await _context.Brokers.FirstOrDefaultAsync(a => a.Id == id);
            if (brokerToUpdate != null)
            {
                brokerToUpdate.Name = value.Name;
                brokerToUpdate.PhoneNumber = value.PhoneNumber;
                brokerToUpdate.Email = value.Email;
                brokerToUpdate.ExperienceYears = value.ExperienceYears;
            }
            else
            {
                return;
            }
        }

        public async Task DeleteAsync(int id)
        {
            Broker brokerToRemove =await _context.Brokers.FirstOrDefaultAsync(a => a.Id == id);
            if (brokerToRemove != null)
            {
                _context.Brokers.Remove(brokerToRemove);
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
