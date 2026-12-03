using System.Text;
using ERS.Core.Models;
using ERS.Data;
using ERS.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace ERS.Services;

/// <summary>
/// One place that registers everything of the Core &amp; Identity module, so Program.cs needs only
/// a few lines: <c>builder.Services.AddCoreIdentityModule(builder.Configuration);</c> and
/// <c>app.UseCoreIdentityModule();</c> (before <c>app.UseAuthorization()</c>).
/// </summary>
public static class CoreIdentityExtensions
{
    public static IServiceCollection AddCoreIdentityModule(this IServiceCollection services, IConfiguration configuration)
    {
        var jwt = configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();
        jwt.Validate();    // stops startup with a clear message when the key is missing

        services.AddOptions<JwtOptions>().Bind(configuration.GetSection("Jwt"));
        services.AddOptions<AdminSeedOptions>().Bind(configuration.GetSection("Seed"));

        services.AddHttpContextAccessor();
        services.AddSingleton(TimeProvider.System);

        services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();
        services.AddSingleton<IPasswordHasher<AppUser>, PasswordHasher<AppUser>>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ICurrentUser, CurrentUser>();

        services.AddScoped<IPatientRepository, PatientRepository>();
        services.AddScoped<IPatientService, PatientService>();

        services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        services.AddScoped<IDepartmentService, DepartmentService>();
        services.AddScoped<IStaffRepository, StaffRepository>();
        services.AddScoped<IStaffService, StaffService>();
        services.AddScoped<IShiftRepository, ShiftRepository>();
        services.AddScoped<IShiftService, ShiftService>();

        services.AddHostedService<AdminSeedHostedService>();

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;    // keep the claim names exactly as in the token
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(1),
                    RoleClaimType = JwtClaimNames.Role,
                    NameClaimType = JwtClaimNames.Username
                };
            });
        services.AddAuthorization();

        // Swagger: "Authorize" button for the JWT (adds to the existing AddSwaggerGen in Program.cs)
        services.ConfigureSwaggerGen(options => options.AddJwtBearerSecurity());

        return services;
    }

    /// <summary>Adds the exception middleware and JWT authentication. Call it before UseAuthorization().</summary>
    public static IApplicationBuilder UseCoreIdentityModule(this IApplicationBuilder app)
    {
        app.UseMiddleware<ExceptionHandlingMiddleware>();
        app.UseAuthentication();
        return app;
    }
}
