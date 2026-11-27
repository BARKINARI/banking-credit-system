using Application.Features.CreditTypes.Mappers;
using Application.Features.CreditTypes.Rules;
using Application.Services.Repositories;
using Domain.Entities;
using Domain.Enums;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Mediator;

namespace Application.Features.CreditTypes.Queries.GetById;

public class GetByIdCreditTypeQuery : IRequest<GetByIdCreditTypeResponse>
{
    public Guid Id { get; set; }

    public class GetByIdCreditTypeQueryHandler : IRequestHandler<GetByIdCreditTypeQuery, GetByIdCreditTypeResponse>
    {
        private readonly ICreditTypeRepository _repository;
        private readonly CreditTypeBusinessRules _businessRules;

        public GetByIdCreditTypeQueryHandler(ICreditTypeRepository repository, CreditTypeBusinessRules businessRules)
        {
            _repository = repository;
            _businessRules = businessRules;
        }

        public async Task<GetByIdCreditTypeResponse> Handle(
            GetByIdCreditTypeQuery request,
            CancellationToken cancellationToken
        )
        {
            CreditType? entity = await _repository.GetAsync(
                predicate: ct => ct.Id == request.Id,
                enableTracking: false,
                cancellationToken: cancellationToken
            );
            await _businessRules.CreditTypeShouldExistWhenSelected(entity);

            return CreditTypeMapper.ToGetByIdResponse(entity!);
        }
    }
}

public class GetByIdCreditTypeResponse : IResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public CustomerType CustomerType { get; set; }
    public decimal MinAmount { get; set; }
    public decimal MaxAmount { get; set; }
    public int MinTermMonths { get; set; }
    public int MaxTermMonths { get; set; }
    public decimal BaseInterestRate { get; set; }
    public int MinCreditScore { get; set; }
    public bool IsActive { get; set; }
}
