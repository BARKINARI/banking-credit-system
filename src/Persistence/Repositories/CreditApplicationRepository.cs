using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class CreditApplicationRepository
    : EfRepositoryBase<CreditApplication, Guid, BaseDbContext>,
        ICreditApplicationRepository
{
    public CreditApplicationRepository(BaseDbContext context)
        : base(context) { }
}
