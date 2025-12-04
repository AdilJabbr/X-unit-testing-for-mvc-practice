using Api_For_XUnit_Practice.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Api_For_XUnit_Practice.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    modelBuilder.ApplyConfigurationsFromAssembly(typeof(BaseEntity).Assembly);
        //    base.OnModelCreating(modelBuilder);
        //}
    }
}
