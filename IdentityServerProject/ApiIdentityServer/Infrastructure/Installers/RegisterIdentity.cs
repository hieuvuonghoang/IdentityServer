using ApiIdentityServer.Contracts;
using ApiIdentityServer.Infrastructure.Configs;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ApiIdentityServer.Infrastructure.Installers
{
    public class RegisterIdentity : IServiceRegistration
    {
        public void RegisterAppServices(IServiceCollection services, IConfiguration configuration)
        {
            services.AddIdentityServer()
            .AddInMemoryClients(IdentityConfiguration.Clients)
            .AddInMemoryIdentityResources(IdentityConfiguration.IdentityResources)
            .AddInMemoryApiResources(IdentityConfiguration.ApiResources)
            .AddInMemoryApiScopes(IdentityConfiguration.ApiScopes)
            .AddTestUsers(IdentityConfiguration.TestUsers)
            .AddDeveloperSigningCredential();
        }
    }
}
