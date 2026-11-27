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

namespace Application.Features.CreditApplications.Commands.Reject;

public class RejectCreditApplicationCommand
    : IRequest<RejectedCreditApplicationResponse>,
        ISecuredRequest,
        ILoggableRequest,
        ICacheRemoverRequest
{
    public Guid Id { get; set; }
    public string RejectionReason { get; set; } = string.Empty;

    public string[] Roles => [CreditApplicationsOperationClaims.Admin, CreditApplicationsOperationClaims.Reject];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetCreditApplications"];

    public class RejectCreditApplicationCommandHandler
        : IRequestHandler<RejectCreditApplicationCommand, RejectedCreditApplicationResponse>
    {
        private readonly ICreditApplicationRepository _applicationRepository;
        private readonly CreditApplicationBusinessRules _businessRules;

        public RejectCreditApplicationCommandHandler(
            ICreditApplicationRepository applicationRepository,
            CreditApplicationBusinessRules businessRules
        )
        {
            _applicationRepository = applicationRepository;
            _businessRules = businessRules;
        }

        public async Task<RejectedCreditApplicationResponse> Handle(
            RejectCreditApplicationCommand request,
            CancellationToken cancellationToken
        )
        {
            CreditApplication? application = await _applicationRepository.GetAsync(
                predicate: ca => ca.Id == request.Id,
                cancellationToken: cancellationToken
            );
            await _businessRules.CreditApplicationShouldExistWhenSelected(application);
            await _businessRules.ApplicationShouldBeRejectable(application!);

            application!.Status = CreditApplicationStatus.Rejected;
            application.RejectionReason = request.RejectionReason;
            application.DecisionDate = DateTime.UtcNow;

            await _applicationRepository.UpdateAsync(application);

            return CreditApplicationMapper.ToRejectedResponse(application);
        }
    }
}

public class RejectCreditApplicationCommandValidator : AbstractValidator<RejectCreditApplicationCommand>
{
    public RejectCreditApplicationCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.RejectionReason).NotEmpty().MinimumLength(5).MaximumLength(500);
    }
}

public class RejectedCreditApplicationResponse : IResponse
{
    public Guid Id { get; set; }
    public CreditApplicationStatus Status { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime? DecisionDate { get; set; }
}
