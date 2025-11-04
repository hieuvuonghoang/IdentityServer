using ApiIdentityServer.Contracts;
using ApiIdentityServer.Infrastructure.HealthChecks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System;

namespace ApiIdentityServer.Infrastructure.Installers
{
    internal class RegisterHealthChecks : IServiceRegistration
    {
        public void RegisterAppServices(IServiceCollection services, IConfiguration config)
        {
            //Register HealthChecks and UI
            services.AddHealthChecks()
                    .AddNpgSql(config["ConnectionStrings:PostgreSQLConnectionString"],
                                name: "PostgreSQL",
                                failureStatus: HealthStatus.Unhealthy)
                    .AddSqlServer(
                                connectionString: config["ConnectionStrings:SQLDBConnectionString"],
                                healthQuery: "SELECT 1;",
                                name: "SQL",
                                failureStatus: HealthStatus.Degraded,
                                tags: new string[] { "db", "sql", "sqlserver" });
            services.AddHealthChecksUI();
        }
    }
}
