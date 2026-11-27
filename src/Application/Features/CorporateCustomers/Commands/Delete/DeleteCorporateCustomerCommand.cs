using Application.Features.CorporateCustomers.Constants;
using Application.Features.CorporateCustomers.Mappers;
using Application.Features.CorporateCustomers.Rules;
using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Mediator;

namespace Application.Features.CorporateCustomers.Commands.Delete;

public class DeleteCorporateCustomerCommand
    : IRequest<DeletedCorporateCustomerResponse>,
        ISecuredRequest,
        ILoggableRequest,
        ICacheRemoverRequest
{
    public Guid Id { get; set; }

    public string[] Roles =>
        [
            CorporateCustomersOperationClaims.Admin,
            CorporateCustomersOperationClaims.Write,
            CorporateCustomersOperationClaims.Delete
        ];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetCorporateCustomers"];

    public class DeleteCorporateCustomerCommandHandler
        : IRequestHandler<DeleteCorporateCustomerCommand, DeletedCorporateCustomerResponse>
    {
        private readonly ICorporateCustomerRepository _repository;
        private readonly CorporateCustomerBusinessRules _businessRules;

        public DeleteCorporateCustomerCommandHandler(
            ICorporateCustomerRepository repository,
            CorporateCustomerBusinessRules businessRules
        )
        {
            _repository = repository;
            _businessRules = businessRules;
        }

        public async Task<DeletedCorporateCustomerResponse> Handle(
            DeleteCorporateCustomerCommand request,
            CancellationToken cancellationToken
        )
        {
            CorporateCustomer? entity = await _repository.GetAsync(
                predicate: c => c.Id == request.Id,
                cancellationToken: cancellationToken
            );
            await _businessRules.CorporateCustomerShouldExistWhenSelected(entity);
            await _businessRules.CustomerShouldNotHaveActiveCreditApplications(entity!.Id);

            await _repository.DeleteAsync(entity);

            return CorporateCustomerMapper.ToDeletedResponse(entity!);
        }
    }
}

public class DeletedCorporateCustomerResponse : IResponse
{
    public Guid Id { get; set; }
}
