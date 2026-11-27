using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface ICreditTypeRepository : IAsyncRepository<CreditType, Guid>, IRepository<CreditType, Guid> { }
