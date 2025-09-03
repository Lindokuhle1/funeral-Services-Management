using Amazon.Runtime.Internal;
using Microsoft.VisualStudio.TestPlatform.ObjectModel.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR; // Ensure MediatR is referenced for IRequest

namespace FuneralServicesManagement.Application.Features.CoveragePackages.Commands.CreateCoveragePackage
{
    public record CreateCoveragePackageCommand(
            string Name,
            string Description,
            decimal CoverageAmount,
            decimal MonthlyPremium,
            int NumberOfBeneficiariesAllowed
        ) : IRequest<Guid>; // Ensure IRequest is from MediatR namespace
}
