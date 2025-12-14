using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MyApp.WebApi.Data;
using MyApp.WebApi.Models;
using MyApp.WebApi.ViewModels;

namespace MyApp.WebApi.Services
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _db;
        private readonly IMapper _mapper;

        public StudentService(AppDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public IEnumerable<StudentViewModel> GetAll()
        {
            var students = _db.Students.ToList();
            return _mapper.Map<IEnumerable<StudentViewModel>>(students);
        }

        public StudentViewModel? GetById(int Id)
        {
            var student = _db.Students.Find(Id);
            return student == null ? null : _mapper.Map<StudentViewModel>(student);
        }

        public StudentViewModel Create(StudentViewModel model)
        {
            var entity = _mapper.Map<Student>(model);
            _db.Students.Add(entity);
            _db.SaveChanges();
            return _mapper.Map<StudentViewModel>(entity);
        }

        public StudentViewModel? Update(int Id, StudentViewModel model)
        {
            var entity = _db.Students.Find(Id);
            if (entity == null) return null;

            _mapper.Map(model, entity);
            _db.SaveChanges();
            return _mapper.Map<StudentViewModel>(entity);
        }

        public bool Delete(int Id)
        {
            var entity = _db.Students.Find(Id);
            if (entity == null) return false;

            _db.Students.Remove(entity);
            _db.SaveChanges();
            return true;
        }
    }

    public class AssignmentService : IAssignmentService
    {
        private readonly AppDbContext _db;
        private readonly IMapper _mapper;

        public AssignmentService(AppDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public IEnumerable<AssignmentViewModel> GetAll()
        {
            var assignments = _db.Assignments.ToList();
            return _mapper.Map<IEnumerable<AssignmentViewModel>>(assignments);
        }

        public AssignmentViewModel? GetById(int Id)
        {
            var entity = _db.Assignments.Find(Id);
            return entity == null ? null : _mapper.Map<AssignmentViewModel>(entity);
        }

        public AssignmentViewModel Create(AssignmentViewModel model)
        {
            var entity = _mapper.Map<Assignment>(model);
            _db.Assignments.Add(entity);
            _db.SaveChanges();
            return _mapper.Map<AssignmentViewModel>(entity);
        }

        public AssignmentViewModel? Update(int Id, AssignmentViewModel model)
        {
            var entity = _db.Assignments.Find(Id);
            if (entity == null) return null;

            _mapper.Map(model, entity);
            _db.SaveChanges();
            return _mapper.Map<AssignmentViewModel>(entity);
        }

        public bool Delete(int Id)
        {
            var entity = _db.Assignments.Find(Id);
            if (entity == null) return false;

            _db.Assignments.Remove(entity);
            _db.SaveChanges();
            return true;
        }
    }
}
