using StudentRecordSystem.Models;

namespace StudentRecordSystem.Services
{
    public interface IStudentService
    {
        Task<List<Student>> GetAll();
        Task<Student> GetById(int id);
        Task<List<Course>> GetCourses(int id);
        Task Create(Student student);
        Task Update(int id, Student student);
        Task Delete(int id);
        Task BulkInsert(List<Student> students);
        Task<List<Student>> WithCourses();
        Task<int> Count();
        Task<List<Student>> FullDetails();
    }
}