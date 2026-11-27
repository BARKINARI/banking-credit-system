using Application.Features.CreditApplications.Constants;
using Application.Features.CreditApplications.Mappers;
using Application.Features.CreditApplications.Rules;
using Application.Services.Repositories;
using Domain.Entities;
using Domain.Enums;
using FluentValidation;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Mediator;

namespace Application.Features.CreditApplications.Commands.Cancel;

public class CancelCreditApplicationCommand
    : IRequest<CancelledCreditApplicationResponse>,
        ISecuredRequest,
        ILoggableRequest,
        ICacheRemoverRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [CreditApplicationsOperationClaims.Admin, CreditApplicationsOperationClaims.Cancel];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetCreditApplications"];

    public class CancelCreditApplicationCommandHandler
        : IRequestHandler<CancelCreditApplicationCommand, CancelledCreditApplicationResponse>
    {
        private readonly ICreditApplicationRepository _applicationRepository;
        private readonly CreditApplicationBusinessRules _businessRules;

        public CancelCreditApplicationCommandHandler(
            ICreditApplicationRepository applicationRepository,
            CreditApplicationBusinessRules businessRules
        )
        {
            _applicationRepository = applicationRepository;
            _businessRules = businessRules;
        }

        public async Task<CancelledCreditApplicationResponse> Handle(
            CancelCreditApplicationCommand request,
            CancellationToken cancellationToken
        )
        {
            CreditApplication? application = await _applicationRepository.GetAsync(
                predicate: ca => ca.Id == request.Id,
                cancellationToken: cancellationToken
            );
            await _businessRules.CreditApplicationShouldExistWhenSelected(application);
            await _businessRules.ApplicationShouldBeCancellable(application!);

            application!.Status = CreditApplicationStatus.Cancelled;
            application.DecisionDate = DateTime.UtcNow;

            await _applicationRepository.UpdateAsync(application);

            return CreditApplicationMapper.ToCancelledResponse(application);
        }
    }
}

public class CancelCreditApplicationCommandValidator : AbstractValidator<CancelCreditApplicationCommand>
{
    public CancelCreditApplicationCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
    }
}

public class CancelledCreditApplicationResponse : IResponse
{
    public Guid Id { get; set; }
    public CreditApplicationStatus Status { get; set; }
    public DateTime? DecisionDate { get; set; }
}
