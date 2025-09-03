using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuneralServicesManagement.Domain.Entities
{
    public class Member
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string IdNumber { get; set; } = string.Empty;
        public string PackageType { get; set; } = string.Empty; // e.g., Standard, Premium
        public string BeneficiaryName { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;
    }
}
