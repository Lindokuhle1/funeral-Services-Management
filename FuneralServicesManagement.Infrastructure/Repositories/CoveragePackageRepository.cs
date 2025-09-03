using FuneralServicesManagement.Application.Interfaces;
using FuneralServicesManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuneralServicesManagement.Infrastructure.Repositories
{
    public class CoveragePackageRepository : ICoveragePackageRepository
    {
        private readonly AppDbContext _context;

        public CoveragePackageRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<CoveragePackage> AddAsync(CoveragePackage package)
        {
            _context.CoveragePackages.Add(package);
            await _context.SaveChangesAsync();
            return package;
        }

        public async Task<bool> DeleteAsync(Guid id) // Updated return type to match the interface
        {
            var package = await _context.CoveragePackages.FindAsync(id);
            if (package != null)
            {
                _context.CoveragePackages.Remove(package);
                await _context.SaveChangesAsync();
                return true; // Return true if deletion is successful
            }
            return false; // Return false if the package was not found
        }

        public async Task<IEnumerable<CoveragePackage>> GetAllAsync()
        {
            return await _context.CoveragePackages.ToListAsync();
        }

        public async Task<CoveragePackage?> GetByIdAsync(Guid id)
        {
            return await _context.CoveragePackages.FindAsync(id);
        }

        public async Task<CoveragePackage> UpdateAsync(CoveragePackage package)
        {
            _context.CoveragePackages.Update(package);
            await _context.SaveChangesAsync();
            return package;
        }
    }
}
