using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;
using CIToolkit4.Models;

namespace CIToolkit4.Services
{
    public class SoftwareDatabase
    {
        private readonly SQLiteAsyncConnection _db;

        public SoftwareDatabase(string dbPath)
        {
            _db = new SQLiteAsyncConnection(dbPath);
            _db.CreateTableAsync<SoftwareApp>().Wait();
        }

        public async Task<List<SoftwareApp>> GetAllAsync()
        {
            return await _db.Table<SoftwareApp>().ToListAsync();
        }

        public async Task<SoftwareApp?> GetByIdAsync(int id)
        {
            return await _db.Table<SoftwareApp>()
               .Where(x => x.Id == id)
               .FirstOrDefaultAsync();
        }

        public async Task InsertAsync(SoftwareApp app)
        {
            await _db.InsertAsync(app);
        }

        public async Task UpdateAsync(SoftwareApp app)
        {
            await _db.UpdateAsync(app);
        }

        public async Task DeleteAsync(SoftwareApp app)
        {
            await _db.DeleteAsync(app);
        }
    }
}
