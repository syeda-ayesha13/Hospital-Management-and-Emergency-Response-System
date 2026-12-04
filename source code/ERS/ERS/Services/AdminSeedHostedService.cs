using ERS.Core.Models;
using ERS.Data;
using ERS.DTOs;
using Microsoft.Extensions.Options;

namespace ERS.Services;

/// <summary>
/// At startup, creates the first Admin from configuration (Seed:AdminUsername / Seed:AdminPassword),
/// but only when no Admin exists yet. A problem here is logged and never stops the application.
/// </summary>
public sealed class AdminSeedHostedService : IHostedService
{
    private readonly IServiceScopeFactory _scopes;
    private readonly AdminSeedOptions _options;
    private readonly ILogger<AdminSeedHostedService> _logger;

    public AdminSeedHostedService(
        IServiceScopeFactory scopes, IOptions<AdminSeedOptions> options, ILogger<AdminSeedHostedService> logger)
    {
        _scopes = scopes;
        _options = options.Value;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_options.AdminUsername) || string.IsNullOrWhiteSpace(_options.AdminPassword))
        {
            _logger.LogInformation("First-admin seeding skipped: Seed:AdminUsername / Seed:AdminPassword are not configured.");
            return;
        }

        try
        {
            using var scope = _scopes.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IUserRepository>();
            if (await repository.AnyAdminAsync(cancellationToken))
            {
                _logger.LogInformation("First-admin seeding skipped: an Admin already exists.");
                return;
            }

            var users = scope.ServiceProvider.GetRequiredService<IUserService>();
            await users.CreateAsync(
                new CreateUserDto(_options.AdminUsername, _options.AdminPassword, Roles.Admin, null, null),
                cancellationToken);
            _logger.LogInformation("First admin '{Username}' was created from configuration.", _options.AdminUsername);
        }
        catch (Exception ex)
        {
            // Never log the password. The most common cause is a password that breaks the password rules.
            _logger.LogError(ex, "The first admin could not be created from configuration.");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
