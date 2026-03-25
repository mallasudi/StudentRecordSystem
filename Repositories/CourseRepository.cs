using Microsoft.EntityFrameworkCore;
using StudentRecordSystem.Data;
using StudentRecordSystem.Models;

namespace StudentRecordSystem.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly AppDbContext _context;

        public CourseRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Course>> GetAll()
        {
            return await _context.Courses
                .Include(c => c.Modules)
                .ToListAsync();
        }

        public async Task<Course> GetById(int id)
        {
            return await _context.Courses
                .Include(c => c.Modules)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<List<Module>> GetModules(int id)
        {
            return await _context.Modules
                .Where(m => m.CourseId == id)
                .ToListAsync();
        }

        public async Task<List<Student>> GetStudents(int id)
        {
            return await _context.Enrollments
                .Where(e => e.CourseId == id)
                .Select(e => e.Student)
                .ToListAsync();
        }

        public async Task Add(Course course)
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
        }

        public async Task AddModule(Module module)
        {
            _context.Modules.Add(module);
            await _context.SaveChangesAsync();
        }

        public async Task Update(Course course)
        {
            _context.Courses.Update(course);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(Course course)
        {
            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
        }

        public async Task AddBulk(List<Course> courses)
        {
            _context.Courses.AddRange(courses);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Course>> WithDetails()
        {
            return await _context.Courses
                .Include(c => c.Modules)
                .ThenInclude(m => m.ModuleInstructors)
                .ThenInclude(mi => mi.Instructor)
                .ToListAsync();
        }

        public async Task<int> Count()
        {
            return await _context.Courses.CountAsync();
        }

        public async Task<int> TotalCredits()
        {
            return await _context.Modules.SumAsync(m => m.Credits);
        }

        public async Task<List<object>> TopEnrolled()
        {
            return await _context.Enrollments
                .GroupBy(e => e.CourseId)
                .Select(g => new
                {
                    CourseId = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .Cast<object>()
                .ToListAsync();
        }
    }
}