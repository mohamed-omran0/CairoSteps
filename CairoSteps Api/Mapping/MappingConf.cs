using AutoMapper;
using CairoSteps_Api.Model.Domain;
using CairoSteps_Api.Model.DTO;
using Microsoft.AspNetCore.Identity.Data;

namespace CairoSteps_Api.Mapping
{
    public class MappingConf : Profile
    {
        public MappingConf()
        {
            CreateMap<Region, CreatRegionDto>().ReverseMap();
            CreateMap<Region, RegionDto>().ReverseMap();
            CreateMap<RegionDto, CreatRegionDto>().ReverseMap();
            CreateMap<Region, UpdateRegionDto>().ReverseMap();
            CreateMap<WalkDto,Walk>().ReverseMap();
            CreateMap<CreateWalkDto, Walk>().ReverseMap();
            CreateMap<UpdateWalkDto, Walk>().ReverseMap();
            CreateMap<RegesterRequestDto, UserDto>().ReverseMap();
            CreateMap<RegesterRequestDto, ApplicationUser>().ReverseMap();
            CreateMap<UserDto, ApplicationUser>().ReverseMap();
            CreateMap<RegesterRequestDto, ApplicationUser>().ReverseMap();

        }
    }
}
