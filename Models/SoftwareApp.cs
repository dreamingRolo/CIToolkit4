using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace CIToolkit4.Models
{
    public class SoftwareApp
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public string LicenseType { get; set; } = "";
        public string Platform { get; set; } = "";
        public string Description { get; set; } = "";
        public string Website { get; set; } = "";
        public string AlternativeTo { get; set; } = "";
        public string InstallLink { get; set; } = "";
        public float Price { get; set; }
    }
}
