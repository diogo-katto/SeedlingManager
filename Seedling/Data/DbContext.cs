using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Seedling.Models;

namespace Seedling.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext>options)
                :base(options){}

       public DbSet<SeedlingRecord> Seedlings { get; set; } 

       public DbSet<User> Users{get;set;}    
    }
}    