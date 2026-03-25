using StudentRecordSystem.Models;

namespace StudentRecordSystem.Repositories
{
    public interface IStudentRepository
    {
        Task<List<Student>> GetAll();
        Task<Student> GetById(int id);
        Task<List<Course>> GetCourses(int id);
        Task Add(Student student);
        Task Update(Student student);
        Task Delete(Student student);
        Task AddBulk(List<Student> students);
        Task<List<Student>> WithCourses();
        Task<int> Count();
        Task<List<Student>> FullDetails();
    }
}