using AutoMapper;
using WebApi.Data.Entity;
using WebApi.DTO;
using WebApi.DTO.Response;
using WebApi.DTO.Request;

namespace WebApi.Infrastructure.Configs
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
