using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class CreditInstallmentRepository
    : EfRepositoryBase<CreditInstallment, Guid, BaseDbContext>,
        ICreditInstallmentRepository
{
    public CreditInstallmentRepository(BaseDbContext context)
        : base(context) { }
}
