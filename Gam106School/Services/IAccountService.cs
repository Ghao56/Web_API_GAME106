using Gam106School.Dtos.Account;

namespace Gam106School.Services;

public interface IAccountService
{
    Task<MeResponse> GetProfileAsync(CancellationToken cancellationToken);

    Task ChangePasswordAsync(ChangePasswordRequest request, CancellationToken cancellationToken);
}
