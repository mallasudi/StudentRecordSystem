using StudentRecordSystem.Models;
using StudentRecordSystem.Repositories;

namespace StudentRecordSystem.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _repo;

        public CourseService(ICourseRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<object>> GetAll()
        {
            var courses = await _repo.GetAll();

            // module count add gareko
            return courses.Select(c => new
            {
                c.Id,
                c.Name,
                c.DurationYears,
                ModuleCount = c.Modules.Count
            }).Cast<object>().ToList();
        }

        public async Task<Course> GetById(int id) => await _repo.GetById(id);

        public async Task<List<Module>> GetModules(int id) => await _repo.GetModules(id);

        public async Task<List<Student>> GetStudents(int id) => await _repo.GetStudents(id);

        public async Task Create(Course course) => await _repo.Add(course);

        public async Task AddModule(int id, Module module)
        {
            module.CourseId = id;
            await _repo.AddModule(module);
        }

        public async Task Update(int id, Course updated)
        {
            var course = await _repo.GetById(id);
            if (course == null) return;

            course.Name = updated.Name;
            course.DurationYears = updated.DurationYears;

            await _repo.Update(course);
        }

        public async Task Delete(int id)
        {
            var course = await _repo.GetById(id);
            if (course == null) return;

            await _repo.Delete(course);
        }

        public async Task BulkInsert(List<Course> courses) => await _repo.AddBulk(courses);

        public async Task<List<Course>> WithDetails() => await _repo.WithDetails();

        public async Task<int> Count() => await _repo.Count();

        public async Task<int> TotalCredits() => await _repo.TotalCredits();

        public async Task<List<object>> TopEnrolled() => await _repo.TopEnrolled();
    }
}