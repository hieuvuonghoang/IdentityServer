using WebApi.Contracts;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System;

namespace WebApi.Infrastructure.Installers
{
    internal class RegisterHealthChecks : IServiceRegistration
    {
        public void RegisterAppServices(IServiceCollection services, IConfiguration config)
        {
            //Register HealthChecks and UI
            services.AddHealthChecks()
                    .AddUrlGroup(new Uri(config["ApiResourceBaseUrls:AuthServer"]),
                                name: "Auth Server",
                                failureStatus: HealthStatus.Degraded)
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
