using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CIToolkit4.Models;

namespace CIToolkit4.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<SoftwareApp> SoftwareApps => Set<SoftwareApp>();

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
            Database.EnsureCreated(); // creates DB if missing
        }
    }
}
