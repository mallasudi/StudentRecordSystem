using StudentRecordSystem.Models;
using StudentRecordSystem.Repositories;

namespace StudentRecordSystem.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;

        public StudentService(IStudentRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Student>> GetAll() => await _repo.GetAll();

        public async Task<Student> GetById(int id) => await _repo.GetById(id);

        public async Task<List<Course>> GetCourses(int id) => await _repo.GetCourses(id);

        public async Task Create(Student student) => await _repo.Add(student);

        public async Task Update(int id, Student student)
        {
            var s = await _repo.GetById(id);
            if (s == null) return;

            s.FirstName = student.FirstName;
            s.LastName = student.LastName;
            s.Email = student.Email;

            await _repo.Update(s);
        }

        public async Task Delete(int id)
        {
            var s = await _repo.GetById(id);
            if (s == null) return;

            await _repo.Delete(s);
        }

        public async Task BulkInsert(List<Student> students) => await _repo.AddBulk(students);

        public async Task<List<Student>> WithCourses() => await _repo.WithCourses();

        public async Task<int> Count() => await _repo.Count();

        public async Task<List<Student>> FullDetails() => await _repo.FullDetails();
    }
}