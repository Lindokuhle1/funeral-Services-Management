using FuneralServicesManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace FuneralServicesManagement.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // DbSets for your entities
        public DbSet<CoveragePackage> CoveragePackages { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Claim> Claims { get; set; }
        
    }
}
