using MyApp.WebApi.ViewModels;

namespace MyApp.WebApi.Services
{
    public interface IStudentService
    {
        IEnumerable<StudentViewModel> GetAll();
        StudentViewModel? GetById(int Id);
        StudentViewModel Create(StudentViewModel model);
        StudentViewModel? Update(int Id, StudentViewModel model);
        bool Delete(int Id);
    }

    public interface IAssignmentService
    {
        IEnumerable<AssignmentViewModel> GetAll();
        AssignmentViewModel? GetById(int Id);
        AssignmentViewModel Create(AssignmentViewModel model);
        AssignmentViewModel? Update(int Id, AssignmentViewModel model);
        bool Delete(int Id);
    }
}
