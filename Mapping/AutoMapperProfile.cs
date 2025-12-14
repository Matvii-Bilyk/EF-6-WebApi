using AutoMapper;
using MyApp.WebApi.Models;
using MyApp.WebApi.ViewModels;

namespace MyApp.WebApi.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Assignment, AssignmentViewModel>().ReverseMap();
            CreateMap<Student, StudentViewModel>().ReverseMap();
        }
    }
}
