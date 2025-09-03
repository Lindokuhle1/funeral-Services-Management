using FuneralServicesManagement.Application.Interfaces;
using FuneralServicesManagement.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuneralServicesManagement.Application.Features.CoveragePackages.Commands.CreateCoveragePackage
{
    public class CreateCoveragePackageHandler : IRequestHandler<CreateCoveragePackageCommand, Guid>
    {
        private readonly ICoveragePackageRepository _repository;

        public CreateCoveragePackageHandler(ICoveragePackageRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> Handle(CreateCoveragePackageCommand request, CancellationToken cancellationToken)
        {
            var package = new CoveragePackage
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                CoverageAmount = request.CoverageAmount,
                MonthlyPremium = request.MonthlyPremium,
                NumberOfBeneficiariesAllowed = request.NumberOfBeneficiariesAllowed
            };

            await _repository.AddAsync(package);

            return package.Id;
        }
    }
}
