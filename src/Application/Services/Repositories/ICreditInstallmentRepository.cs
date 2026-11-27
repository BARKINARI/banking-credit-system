using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface ICreditInstallmentRepository
    : IAsyncRepository<CreditInstallment, Guid>,
        IRepository<CreditInstallment, Guid> { }
