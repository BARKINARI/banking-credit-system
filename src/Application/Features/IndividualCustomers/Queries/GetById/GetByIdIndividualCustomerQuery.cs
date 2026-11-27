using Application.Features.IndividualCustomers.Constants;
using Application.Features.IndividualCustomers.Mappers;
using Application.Features.IndividualCustomers.Rules;
using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Mediator;

namespace Application.Features.IndividualCustomers.Queries.GetById;

public class GetByIdIndividualCustomerQuery : IRequest<GetByIdIndividualCustomerResponse>, ISecuredRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [IndividualCustomersOperationClaims.Admin, IndividualCustomersOperationClaims.Read];

    public class GetByIdIndividualCustomerQueryHandler
        : IRequestHandler<GetByIdIndividualCustomerQuery, GetByIdIndividualCustomerResponse>
    {
        private readonly IIndividualCustomerRepository _repository;
        private readonly IndividualCustomerBusinessRules _businessRules;

        public GetByIdIndividualCustomerQueryHandler(
            IIndividualCustomerRepository repository,
            IndividualCustomerBusinessRules businessRules
        )
        {
            _repository = repository;
            _businessRules = businessRules;
        }

        public async Task<GetByIdIndividualCustomerResponse> Handle(
            GetByIdIndividualCustomerQuery request,
            CancellationToken cancellationToken
        )
        {
            IndividualCustomer? entity = await _repository.GetAsync(
                predicate: c => c.Id == request.Id,
                enableTracking: false,
                cancellationToken: cancellationToken
            );
            await _businessRules.IndividualCustomerShouldExistWhenSelected(entity);

            return IndividualCustomerMapper.ToGetByIdResponse(entity!);
        }
    }
}

public class GetByIdIndividualCustomerResponse : IResponse
{
    public Guid Id { get; set; }
    public string CustomerNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string NationalIdentity { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public decimal MonthlyIncome { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public int CreditScore { get; set; }
    public bool IsActive { get; set; }
}
