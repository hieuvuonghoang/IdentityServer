using System.Threading.Tasks;

namespace ApiIdentityServer.Contracts
{
    public interface IAuthServerConnect
    {
        Task<string> RequestClientCredentialsTokenAsync();
    }
}
