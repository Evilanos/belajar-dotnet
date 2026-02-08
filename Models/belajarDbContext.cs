using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace backendtest.Models
{
    public class belajarDbContext : DbContext
    {
        public belajarDbContext(DbContextOptions<belajarDbContext> options) : base(options)
        {
        }

        public DbSet<Pokemon> Pokemon { get; set; }
    }

    
}