using AutoMapper;
using MyApp.WebApi.Models;
using MyApp.WebApi.ViewModels;

namespace WebApplication1.ViewModels
{
    public class ApiProfile : Profile
    {
        public ApiProfile()
        {
            CreateMap<Assignment, AssignmentViewModel>().ReverseMap();
            CreateMap<Student, StudentViewModel>().ReverseMap();
        }
    }


}
