using Microsoft.Extensions.Options;

namespace Gam106School.Auth;

public sealed class JwtOptionsValidator(IHostEnvironment environment) : IValidateOptions<JwtOptions>
{
    private const int MinimumKeyLength = 32;

    public ValidateOptionsResult Validate(string? name, JwtOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.Issuer) || string.IsNullOrWhiteSpace(options.Audience))
        {
            return ValidateOptionsResult.Fail("Jwt:Issuer và Jwt:Audience là bắt buộc.");
        }

        if (options.ExpiryMinutes <= 0)
        {
            return ValidateOptionsResult.Fail("Jwt:ExpiryMinutes phải lớn hơn 0.");
        }

        if (string.IsNullOrWhiteSpace(options.Key))
        {
            return ValidateOptionsResult.Fail("Jwt:Key là bắt buộc.");
        }

        if (!environment.IsDevelopment() && options.Key.Length < MinimumKeyLength)
        {
            return ValidateOptionsResult.Fail(
                $"Jwt:Key phải có ít nhất {MinimumKeyLength} ký tự ngoài môi trường Development.");
        }

        return ValidateOptionsResult.Success;
    }
}
