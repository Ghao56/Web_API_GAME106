using Gam106School.Auth;
using Gam106School.Common;
using Gam106School.Common.Exceptions;
using Gam106School.Data;
using Gam106School.Dtos.Auth;
using Microsoft.EntityFrameworkCore;

namespace Gam106School.Services;

public sealed class AuthService(
    AppDbContext db,
    JwtTokenService tokenService,
    AuthCookieWriter cookieWriter,
    TokenDenylist tokenDenylist,
    CurrentUser currentUser) : IAuthService
{
    private static readonly string DummyPasswordHash =
        PasswordHasher.Hash(Guid.NewGuid().ToString("N"));

    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var username = request.Username.Trim();

        var teacher = await db.Teachers.AsNoTracking()
            .FirstOrDefaultAsync(item => item.Code == username, cancellationToken);
        if (teacher is not null)
        {
            VerifyPassword(request.Password, teacher.PasswordHash);
            return IssueToken(teacher.TeacherId, Constants.TeacherRole, teacher.Code, teacher.FullName);
        }

        var student = await db.Students.AsNoTracking()
            .FirstOrDefaultAsync(item => item.Code == username, cancellationToken);
        if (student is null)
        {
            // Chạy verify giả để thời gian phản hồi không tiết lộ tài khoản có tồn tại hay không.
            PasswordHasher.Verify(request.Password, DummyPasswordHash);
            throw InvalidCredentials();
        }

        VerifyPassword(request.Password, student.PasswordHash);
        return IssueToken(student.StudentId, Constants.StudentRole, student.Code, student.FullName);
    }

    public void Logout()
    {
        if (currentUser.TokenId is { } tokenId && currentUser.ExpiresAt is { } expiresAt)
        {
            tokenDenylist.Deny(tokenId, expiresAt);
        }

        cookieWriter.Delete();
    }

    private LoginResponse IssueToken(int userId, string role, string code, string fullName)
    {
        var issuedToken = tokenService.Create(userId, role, code);
        cookieWriter.Write(issuedToken.Token, issuedToken.ExpiresAt);
        return new LoginResponse(role, code, fullName);
    }

    private static void VerifyPassword(string password, string passwordHash)
    {
        if (!PasswordHasher.Verify(password, passwordHash))
        {
            throw InvalidCredentials();
        }
    }

    private static UnauthorizedException InvalidCredentials() =>
        new("Sai tài khoản hoặc mật khẩu");
}
