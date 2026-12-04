namespace Gam106School.Common;

public static class PasswordHasher
{
    public static string Hash(string password) =>
        BCrypt.Net.BCrypt.HashPassword(password, Constants.PasswordWorkFactor);

    public static bool Verify(string password, string passwordHash) =>
        BCrypt.Net.BCrypt.Verify(password, passwordHash);

    public static string HashDefaultPassword() => Hash(Constants.DefaultPassword);
}
