using Microsoft.EntityFrameworkCore;
using PeripheralStore.Api.Models;
using System.Collections.Generic;

namespace PeripheralStore.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Peripheral> Peripherals { get; set; }
    }
}
