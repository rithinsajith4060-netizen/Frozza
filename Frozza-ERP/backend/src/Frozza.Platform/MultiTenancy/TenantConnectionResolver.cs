using Frozza.BuildingBlocks.Exceptions;
using Frozza.Platform.Control.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Frozza.Platform.MultiTenancy;

public interface ITenantConnectionResolver
{
    Task<string> ResolveConnectionStringAsync(Guid tenantId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Resolves tenant DB connection from Control DB mapping.
/// Production: ConnectionSecretName should map to Azure Key Vault / secret store — never store raw passwords in tables.
/// </summary>
public sealed class TenantConnectionResolver : ITenantConnectionResolver
{
    private readonly ControlDbContext _controlDb;
    private readonly IConfiguration _configuration;

    public TenantConnectionResolver(ControlDbContext controlDb, IConfiguration configuration)
    {
        _controlDb = controlDb;
        _configuration = configuration;
    }

    public async Task<string> ResolveConnectionStringAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        var mapping = await _controlDb.DatabaseMappings.AsNoTracking()
            .FirstOrDefaultAsync(x => x.TenantId == tenantId && x.IsActive, cancellationToken);

        if (mapping is null)
        {
            throw new TenantResolutionException($"No database mapping found for tenant '{tenantId}'.");
        }

        if (string.Equals(mapping.IsolationMode, "Shared", StringComparison.OrdinalIgnoreCase))
        {
            return _configuration.GetConnectionString("SharedTenant")
                ?? throw new TenantResolutionException("SharedTenant connection string is not configured.");
        }

        if (!string.IsNullOrWhiteSpace(mapping.ConnectionSecretName))
        {
            var secretValue = _configuration[$"TenantSecrets:{mapping.ConnectionSecretName}"];
            if (!string.IsNullOrWhiteSpace(secretValue))
            {
                return secretValue;
            }
        }

        var dedicated = _configuration.GetConnectionString($"Tenant:{tenantId}");
        if (!string.IsNullOrWhiteSpace(dedicated))
        {
            return dedicated;
        }

        throw new TenantResolutionException(
            $"Unable to resolve connection for tenant '{tenantId}'. Configure TenantSecrets or Tenant:{{id}} connection string.");
    }
}
