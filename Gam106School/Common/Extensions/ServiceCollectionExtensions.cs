using System.Security.Claims;
using System.Text;
using Gam106School.Auth;
using Gam106School.Common;
using Gam106School.Data;
using Gam106School.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MySqlConnector;

namespace Gam106School.Common.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDataAccess(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Thiếu connection string 'Default'.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseMySql(
                connectionString,
                ServerVersion.AutoDetect(BuildServerConnectionString(connectionString))));

        return services;
    }

    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services)
    {
        services.AddOptions<JwtOptions>()
            .BindConfiguration(JwtOptions.SectionName)
            .ValidateOnStart();
        services.AddSingleton<IValidateOptions<JwtOptions>, JwtOptionsValidator>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((bearerOptions, jwtOptionsAccessor) =>
            {
                var jwtOptions = jwtOptionsAccessor.Value;

                bearerOptions.MapInboundClaims = false;
                bearerOptions.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwtOptions.Audience,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key)),
                    NameClaimType = Constants.IdClaimType,
                    RoleClaimType = Constants.RoleClaimType,
                    ClockSkew = TimeSpan.Zero
                };
                bearerOptions.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        if (context.Request.Cookies.TryGetValue(Constants.AuthCookieName, out var token))
                        {
                            context.Token = token;
                        }

                        return Task.CompletedTask;
                    },
                    OnTokenValidated = context =>
                    {
                        var tokenDenylist = context.HttpContext.RequestServices
                            .GetRequiredService<TokenDenylist>();
                        var tokenId = context.Principal?.FindFirstValue(Constants.TokenIdClaimType);

                        if (tokenId is null || tokenDenylist.IsDenied(tokenId))
                        {
                            context.Fail("Token đã bị thu hồi.");
                        }

                        return Task.CompletedTask;
                    },
                    OnChallenge = async context =>
                    {
                        context.HandleResponse();
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;

                        await context.HttpContext.RequestServices
                            .GetRequiredService<IProblemDetailsService>()
                            .WriteAsync(new ProblemDetailsContext
                            {
                                HttpContext = context.HttpContext,
                                ProblemDetails =
                                {
                                    Status = StatusCodes.Status401Unauthorized,
                                    Title = "Chưa xác thực",
                                    Detail = "Vui lòng đăng nhập để tiếp tục."
                                }
                            });
                    },
                    OnForbidden = async context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;

                        await context.HttpContext.RequestServices
                            .GetRequiredService<IProblemDetailsService>()
                            .WriteAsync(new ProblemDetailsContext
                            {
                                HttpContext = context.HttpContext,
                                ProblemDetails =
                                {
                                    Status = StatusCodes.Status403Forbidden,
                                    Title = "Không có quyền truy cập",
                                    Detail = "Bạn không có quyền thực hiện thao tác này."
                                }
                            });
                    }
                };
            });

        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

        return services;
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddSingleton<TokenDenylist>();
        services.AddScoped<CurrentUser>();
        services.AddScoped<JwtTokenService>();
        services.AddScoped<AuthCookieWriter>();
        services.AddScoped<TeacherScope>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<ITeacherClassService, TeacherClassService>();
        services.AddScoped<ITeacherStudentService, TeacherStudentService>();
        services.AddScoped<IStudentService, StudentService>();

        return services;
    }

    // Bỏ Database khi dò phiên bản để AutoDetect chạy được cả khi database chưa tồn tại.
    private static string BuildServerConnectionString(string connectionString)
    {
        var builder = new MySqlConnectionStringBuilder(connectionString)
        {
            Database = string.Empty
        };

        return builder.ConnectionString;
    }
}
