// Argha - 2026-03-02 - #6 - disabled: replaced by PostgresHealthCheck (Phase 8)
// using Microsoft.Extensions.Diagnostics.HealthChecks;
// using Microsoft.Extensions.Logging;
// using RagStack.Infrastructure.Data;
//
// namespace RagStack.Infrastructure.HealthChecks;
//
// /// <summary>
// /// Health check for SQLite database connectivity
// /// </summary>
// public class SqliteHealthCheck : IHealthCheck
// {
//     private readonly RagStackDbContext _dbContext;
//     private readonly ILogger<SqliteHealthCheck> _logger;
//
//     public SqliteHealthCheck(
//         RagStackDbContext dbContext,
//         ILogger<SqliteHealthCheck> logger)
//     {
//         _dbContext = dbContext;
//         _logger = logger;
//     }
//
//     public async Task<HealthCheckResult> CheckHealthAsync(
//         HealthCheckContext context,
//         CancellationToken cancellationToken = default)
//     {
//         try
//         {
//             var canConnect = await _dbContext.Database.CanConnectAsync(cancellationToken);
//             if (canConnect)
//             {
//                 return HealthCheckResult.Healthy("SQLite database reachable");
//             }
//             return HealthCheckResult.Unhealthy("SQLite database cannot connect");
//         }
//         catch (Exception ex)
//         {
//             _logger.LogWarning(ex, "SQLite health check failed");
//             return HealthCheckResult.Unhealthy("SQLite database error", ex);
//         }
//     }
// }
