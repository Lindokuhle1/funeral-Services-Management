using FuneralServicesManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuneralServicesManagement.Application.Interfaces
{
    public interface ICoveragePackageRepository
    {
        Task<CoveragePackage> AddAsync(CoveragePackage package);
        Task<CoveragePackage> GetByIdAsync(Guid id);
        Task<IEnumerable<CoveragePackage>> GetAllAsync();
        Task<CoveragePackage> UpdateAsync(CoveragePackage package);
        Task<bool> DeleteAsync(Guid id);
    }
}
