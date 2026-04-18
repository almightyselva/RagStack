using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using RagStack.Infrastructure.Data;

namespace RagStack.Infrastructure.HealthChecks;

public class SqlServerHealthCheck : IHealthCheck
{
    private readonly RagStackDbContext _dbContext;
    private readonly ILogger<SqlServerHealthCheck> _logger;

    public SqlServerHealthCheck(
        RagStackDbContext dbContext,
        ILogger<SqlServerHealthCheck> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var canConnect = await _dbContext.Database.CanConnectAsync(cancellationToken);
            if (canConnect)
            {
                return HealthCheckResult.Healthy("SQL Server database reachable");
            }

            return HealthCheckResult.Unhealthy("SQL Server database cannot connect");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "SQL Server health check failed");
            return HealthCheckResult.Unhealthy("SQL Server database error", ex);
        }
    }
}
