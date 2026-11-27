using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using NArchitecture.Core.Security.Constants;
using NArchitecture.Core.Security.Enums;
using NArchitecture.Core.Security.Hashing;
using Persistence.Contexts;

namespace Persistence.Seeds;

public sealed class AdminUserSeeder(BaseDbContext context)
{
    public async Task SeedAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        string normalizedEmail = email.Trim().ToLowerInvariant();
        bool adminExists = await context.Users.AnyAsync(u => u.Email == normalizedEmail, cancellationToken);
        if (adminExists)
            return;

        HashingHelper.CreatePasswordHash(password, out byte[] passwordHash, out byte[] passwordSalt);

        User adminUser = new()
        {
            Id = Guid.NewGuid(),
            Email = normalizedEmail,
            PasswordHash = passwordHash,
            PasswordSalt = passwordSalt,
            AuthenticatorType = AuthenticatorType.None,
            CreatedDate = DateTime.UtcNow
        };

        await context.Users.AddAsync(adminUser, cancellationToken);

        OperationClaim? adminClaim = await context.OperationClaims.FirstOrDefaultAsync(
            oc => oc.Name == GeneralOperationClaims.Admin,
            cancellationToken
        );

        if (adminClaim is not null)
        {
            await context.UserOperationClaims.AddAsync(
                new UserOperationClaim
                {
                    Id = Guid.NewGuid(),
                    UserId = adminUser.Id,
                    OperationClaimId = adminClaim.Id,
                    CreatedDate = DateTime.UtcNow
                },
                cancellationToken
            );
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
