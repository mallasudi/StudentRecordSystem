using StudentRecordSystem.Models;

namespace StudentRecordSystem.Services
{
    public interface ICourseService
    {
        Task<List<object>> GetAll();
        Task<Course> GetById(int id);
        Task<List<Module>> GetModules(int id);
        Task<List<Student>> GetStudents(int id);
        Task Create(Course course);
        Task AddModule(int id, Module module);
        Task Update(int id, Course course);
        Task Delete(int id);
        Task BulkInsert(List<Course> courses);
        Task<List<Course>> WithDetails();
        Task<int> Count();
        Task<int> TotalCredits();
        Task<List<object>> TopEnrolled();
    }
}