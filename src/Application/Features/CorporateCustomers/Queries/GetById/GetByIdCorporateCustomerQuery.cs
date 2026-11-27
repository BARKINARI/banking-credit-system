using Application.Features.CorporateCustomers.Constants;
using Application.Features.CorporateCustomers.Mappers;
using Application.Features.CorporateCustomers.Rules;
using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Mediator;

namespace Application.Features.CorporateCustomers.Queries.GetById;

public class GetByIdCorporateCustomerQuery : IRequest<GetByIdCorporateCustomerResponse>, ISecuredRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [CorporateCustomersOperationClaims.Admin, CorporateCustomersOperationClaims.Read];

    public class GetByIdCorporateCustomerQueryHandler
        : IRequestHandler<GetByIdCorporateCustomerQuery, GetByIdCorporateCustomerResponse>
    {
        private readonly ICorporateCustomerRepository _repository;
        private readonly CorporateCustomerBusinessRules _businessRules;

        public GetByIdCorporateCustomerQueryHandler(
            ICorporateCustomerRepository repository,
            CorporateCustomerBusinessRules businessRules
        )
        {
            _repository = repository;
            _businessRules = businessRules;
        }

        public async Task<GetByIdCorporateCustomerResponse> Handle(
            GetByIdCorporateCustomerQuery request,
            CancellationToken cancellationToken
        )
        {
            CorporateCustomer? entity = await _repository.GetAsync(
                predicate: c => c.Id == request.Id,
                enableTracking: false,
                cancellationToken: cancellationToken
            );
            await _businessRules.CorporateCustomerShouldExistWhenSelected(entity);

            return CorporateCustomerMapper.ToGetByIdResponse(entity!);
        }
    }
}

public class GetByIdCorporateCustomerResponse : IResponse
{
    public Guid Id { get; set; }
    public string CustomerNumber { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string TaxNumber { get; set; } = string.Empty;
    public string TaxOffice { get; set; } = string.Empty;
    public string AuthorizedPersonName { get; set; } = string.Empty;
    public DateOnly FoundationDate { get; set; }
    public decimal AnnualRevenue { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public int CreditScore { get; set; }
    public bool IsActive { get; set; }
}
