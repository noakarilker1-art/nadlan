
using System.Drawing;
using System;
using System.Data;
using ProjectNoaNadlan.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace ProjectNoaNadlan
{
    public class DataContext : DbContext
    {
        public DbSet<Asset> Assets { get; set; }
        public DbSet<PropertyOwner> Properties { get; set; }
        public DbSet<Broker> Brokers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=NadlanNoa_db");
        }

    }


}

