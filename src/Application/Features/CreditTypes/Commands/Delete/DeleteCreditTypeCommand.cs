using Application.Features.CreditTypes.Constants;
using Application.Features.CreditTypes.Mappers;
using Application.Features.CreditTypes.Rules;
using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Mediator;

namespace Application.Features.CreditTypes.Commands.Delete;

public class DeleteCreditTypeCommand
    : IRequest<DeletedCreditTypeResponse>,
        ISecuredRequest,
        ILoggableRequest,
        ICacheRemoverRequest
{
    public Guid Id { get; set; }

    public string[] Roles =>
        [CreditTypesOperationClaims.Admin, CreditTypesOperationClaims.Write, CreditTypesOperationClaims.Delete];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetCreditTypes"];

    public class DeleteCreditTypeCommandHandler : IRequestHandler<DeleteCreditTypeCommand, DeletedCreditTypeResponse>
    {
        private readonly ICreditTypeRepository _repository;
        private readonly CreditTypeBusinessRules _businessRules;

        public DeleteCreditTypeCommandHandler(ICreditTypeRepository repository, CreditTypeBusinessRules businessRules)
        {
            _repository = repository;
            _businessRules = businessRules;
        }

        public async Task<DeletedCreditTypeResponse> Handle(
            DeleteCreditTypeCommand request,
            CancellationToken cancellationToken
        )
        {
            CreditType? entity = await _repository.GetAsync(
                predicate: ct => ct.Id == request.Id,
                cancellationToken: cancellationToken
            );
            await _businessRules.CreditTypeShouldExistWhenSelected(entity);
            await _businessRules.CreditTypeShouldNotHaveActiveApplications(entity!.Id);

            await _repository.DeleteAsync(entity);

            return CreditTypeMapper.ToDeletedResponse(entity!);
        }
    }
}

public class DeletedCreditTypeResponse : IResponse
{
    public Guid Id { get; set; }
}
