using AutoMapper;
using ApiIdentityServer.Data.Entity;
using ApiIdentityServer.DTO;
using ApiIdentityServer.DTO.Response;
using ApiIdentityServer.DTO.Request;

namespace ApiIdentityServer.Infrastructure.Configs
{
    public class MappingProfileConfiguration: Profile
    {
        public MappingProfileConfiguration()
        {
            CreateMap<Person, CreatePersonRequest>().ReverseMap();
            CreateMap<Person, UpdatePersonRequest>().ReverseMap();
            CreateMap<Person, PersonQueryResponse>().ReverseMap();
        }
    }
}
