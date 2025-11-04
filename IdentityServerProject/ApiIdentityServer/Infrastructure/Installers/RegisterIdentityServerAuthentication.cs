using ApiIdentityServer.Contracts;
using IdentityServer4.AccessTokenValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ApiIdentityServer.Infrastructure.Installers
{
    internal class RegisterApiIdentityServerAuthentication: IServiceRegistration
    {
        public void RegisterAppServices(IServiceCollection services, IConfiguration config)
        {
            //Setup JWT Authentication Handler with ApiIdentityServer4
            //You should register the ApiName a.k.a Audience in your AuthServer
            //More info see: http://docs.ApiIdentityServer.io/en/latest/topics/apis.html
            //For an example on how to build a simple Token server using ApiIdentityServer4,
            //See: http://vmsdurano.com/ApiIdentityServer-and-ApiIdentityServer4-access-control-for-apis/

            services.AddAuthentication(IdentityServerAuthenticationDefaults.AuthenticationScheme)
                    .AddIdentityServerAuthentication(options =>
                    {
                        options.Authority = config["ApiResourceBaseUrls:AuthServer"];
                        options.RequireHttpsMetadata = false;
                        options.ApiName = "api.boilerplate.core";
                    });
        }
    }
}
