using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using CIToolkit4.Models;

namespace CIToolkit4.Services
{
    public class DatabaseService
    {
        private readonly string dbPath =
            Path.Combine(FileSystem.AppDataDirectory, "software.db");

        private SqliteConnection GetConnection()
            => new($"Data Source={dbPath}");

        public async Task InitAsync()
        {
            using var conn = GetConnection();
            await conn.ExecuteAsync(
            @"CREATE TABLE IF NOT EXISTS SoftwareApps (
            Id INTEGER PRIMARY KEY,
            Name TEXT NOT NULL,
            Category TEXT,
            LicenseType TEXT,
            Platform TEXT,
            Description TEXT,
            Website TEXT,
            AlternativeTo TEXT,
            InstallLink TEXT,
            Price REAL
        );");
        }

        public async Task<int> InsertAsync(SoftwareApp app)
        {
            using var conn = GetConnection();
            return await conn.ExecuteAsync(@"
            INSERT OR REPLACE INTO SoftwareApps 
            (Id, Name, Category, LicenseType, Platform, Description, Website, AlternativeTo, InstallLink, Price)
            VALUES (@Id, @Name, @Category, @LicenseType, @Platform, @Description, @Website, @AlternativeTo, @InstallLink, @Price)
        ", app);
        }

        public async Task<List<SoftwareApp>> GetAllAsync()
        {
            using var conn = GetConnection();
            var result = await conn.QueryAsync<SoftwareApp>("SELECT * FROM SoftwareApps");
            return result.ToList();
        }

        public async Task<SoftwareApp?> GetByIdAsync(int id)
        {
            using var conn = GetConnection();
            return await conn.QuerySingleOrDefaultAsync<SoftwareApp>(
                   "SELECT * FROM SoftwareApps WHERE Id = @id", new { id });
        }
    }
}
