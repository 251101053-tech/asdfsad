using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace asdfsadsadf
{
    internal class MyDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)

        // optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=TAU;Trusted_Connection=True;TrustServerCertificate=True;");

        => optionsBuilder.UseSqlite("Data Source =D:\\Tau.db");
    }
}