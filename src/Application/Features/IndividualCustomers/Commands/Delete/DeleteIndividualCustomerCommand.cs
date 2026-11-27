using Application.Features.IndividualCustomers.Constants;
using Application.Features.IndividualCustomers.Mappers;
using Application.Features.IndividualCustomers.Rules;
using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Mediator;

namespace Application.Features.IndividualCustomers.Commands.Delete;

public class DeleteIndividualCustomerCommand
    : IRequest<DeletedIndividualCustomerResponse>,
        ISecuredRequest,
        ILoggableRequest,
        ICacheRemoverRequest
{
    public Guid Id { get; set; }

    public string[] Roles =>
        [
            IndividualCustomersOperationClaims.Admin,
            IndividualCustomersOperationClaims.Write,
            IndividualCustomersOperationClaims.Delete
        ];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetIndividualCustomers"];

    public class DeleteIndividualCustomerCommandHandler
        : IRequestHandler<DeleteIndividualCustomerCommand, DeletedIndividualCustomerResponse>
    {
        private readonly IIndividualCustomerRepository _repository;
        private readonly IndividualCustomerBusinessRules _businessRules;

        public DeleteIndividualCustomerCommandHandler(
            IIndividualCustomerRepository repository,
            IndividualCustomerBusinessRules businessRules
        )
        {
            _repository = repository;
            _businessRules = businessRules;
        }

        public async Task<DeletedIndividualCustomerResponse> Handle(
            DeleteIndividualCustomerCommand request,
            CancellationToken cancellationToken
        )
        {
            IndividualCustomer? entity = await _repository.GetAsync(
                predicate: c => c.Id == request.Id,
                cancellationToken: cancellationToken
            );
            await _businessRules.IndividualCustomerShouldExistWhenSelected(entity);
            await _businessRules.CustomerShouldNotHaveActiveCreditApplications(entity!.Id);

            await _repository.DeleteAsync(entity);

            return IndividualCustomerMapper.ToDeletedResponse(entity!);
        }
    }
}

public class DeletedIndividualCustomerResponse : IResponse
{
    public Guid Id { get; set; }
}
