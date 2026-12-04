using Gam106School.Dtos.Auth;

namespace Gam106School.Services;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);

    void Logout();
}
