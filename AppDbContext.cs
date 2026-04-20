using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Text;
using TOOLKIT_GC_SMART.Entities;

namespace TOOLKIT_GC_SMART
{
    public class AppDbContext : DbContext
    {
        public string _connectionString = "Server=192.168.20.44\\sql;Database=GCSMART_TEST;User Id=gcsmart;Password=Gcsmart123!@#;TrustServerCertificate=True;";

        public DbSet<Notification> Notifications { get; set; }
        public DbSet<UserEntity> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(_connectionString);
        }
    }
}


 