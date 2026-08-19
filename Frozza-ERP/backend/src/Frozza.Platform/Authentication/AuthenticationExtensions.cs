using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Frozza.Platform.Authentication;

public class JwtOptions
{
    public const string SectionName = "Jwt";
    public string Authority { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string? DevSigningKey { get; set; }
    public bool UseDevTokens { get; set; }
}

public static class AuthenticationExtensions
{
    public static IServiceCollection AddFrozzaAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var jwt = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                if (jwt.UseDevTokens && !string.IsNullOrWhiteSpace(jwt.DevSigningKey))
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = false,
                        ValidateAudience = false,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.DevSigningKey)),
                        NameClaimType = "sub",
                        RoleClaimType = "roles"
                    };
                }
                else
                {
                    options.Authority = jwt.Authority;
                    options.Audience = jwt.Audience;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        NameClaimType = "sub",
                        RoleClaimType = "roles"
                    };
                }
            });

        services.AddAuthorization();
        return services;
    }
}
