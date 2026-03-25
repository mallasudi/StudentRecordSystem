using StudentRecordSystem.Models;

namespace StudentRecordSystem.Repositories
{
    public interface ICourseRepository
    {
        Task<List<Course>> GetAll();
        Task<Course> GetById(int id);
        Task<List<Module>> GetModules(int id);
        Task<List<Student>> GetStudents(int id);
        Task Add(Course course);
        Task AddModule(Module module);
        Task Update(Course course);
        Task Delete(Course course);
        Task AddBulk(List<Course> courses);
        Task<List<Course>> WithDetails();
        Task<int> Count();
        Task<int> TotalCredits();
        Task<List<object>> TopEnrolled();
    }
}