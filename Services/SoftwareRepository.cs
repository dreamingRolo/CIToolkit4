using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CIToolkit4.Models;
using CIToolkit4.Data;
using Microsoft.EntityFrameworkCore;


namespace CIToolkit4.Services
{
    public class SoftwareRepository
    {
        private readonly IDbContextFactory<AppDbContext> _dbFactory;

        public SoftwareRepository(IDbContextFactory<AppDbContext> dbFactory)
        {
            _dbFactory = dbFactory;
        }

        /// <summary>
        /// Gets all software items from DB.
        /// If DB is empty, imports from JSON automatically.
        /// </summary>
        public async Task<List<SoftwareApp>> GetAllAsync()
        {
            using var db = _dbFactory.CreateDbContext();

            if (!await db.SoftwareApps.AnyAsync())
            {
                Console.WriteLine("Database empty — restoring from JSON");
                await ResyncFromJson();
            }

            return await db.SoftwareApps
                .OrderBy(a => a.Name)
                .ToListAsync();
        }

        /// <summary>
        /// Gets a single software item by ID.
        /// </summary>
        public async Task<SoftwareApp?> GetByIdAsync(int id)
        {
            using var db = _dbFactory.CreateDbContext();
            return await db.SoftwareApps.FirstOrDefaultAsync(a => a.Id == id);
        }

        /// <summary>
        /// Gets multiple items by list of IDs (for compare view).
        /// </summary>
        public async Task<List<SoftwareApp>> GetByIdsAsync(IEnumerable<int> ids)
        {
            using var db = _dbFactory.CreateDbContext();

            var idList = ids.ToList();

            return await db.SoftwareApps
                .Where(a => idList.Contains(a.Id))
                .OrderBy(a => a.Name)
                .ToListAsync();
        }

        /// <summary>
        /// Fully repopulates DB from JSON file.
        /// </summary>
        public async Task ResyncFromJson()
        {
            using var db = _dbFactory.CreateDbContext();

            Console.WriteLine("Resync: loading JSON");

            var path = "wwwroot/data/software.json";

            if (!File.Exists(path))
            {
                Console.WriteLine("ERROR: Cannot find JSON file at: " + path);
                return;
            }

            var json = await File.ReadAllTextAsync(path);

            List<SoftwareApp>? list;
            try
            {
                list = JsonSerializer.Deserialize<List<SoftwareApp>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (Exception ex)
            {
                Console.WriteLine("JSON parse error: " + ex.Message);
                return;
            }

            if (list == null)
            {
                Console.WriteLine("Resync ERROR: JSON deserialization failed");
                return;
            }

            Console.WriteLine($"Resync: JSON contains {list.Count} records");

            db.SoftwareApps.RemoveRange(db.SoftwareApps);
            await db.SaveChangesAsync();

            db.SoftwareApps.AddRange(list);
            await db.SaveChangesAsync();

            Console.WriteLine($"Database refreshed from JSON, DB now contains {db.SoftwareApps.Count()} entries");
        }
    }
}
