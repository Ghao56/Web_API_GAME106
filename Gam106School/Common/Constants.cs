namespace Gam106School.Common;

public static class Constants
{
    public const string TeacherRole = "Teacher";
    public const string StudentRole = "Student";
    public const string DefaultPassword = "Abc@123";
    public const int PasswordWorkFactor = 12;
    public const string AuthCookieName = "gam106_auth";

    public const string IdClaimType = "sub";
    public const string RoleClaimType = "role";
    public const string CodeClaimType = "code";
    public const string TokenIdClaimType = "jti";
    public const string ExpiresAtClaimType = "exp";
}
