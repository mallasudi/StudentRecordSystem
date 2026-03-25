using System.ComponentModel.DataAnnotations;

namespace StudentRecordSystem.Models
{
    public class Module
    {
        [Key]
        public int Id { get; set; }

        public string Title { get; set; }
        public int Credits { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }

        public List<ModuleInstructor> ModuleInstructors { get; set; }
    }
}

// basic module class with properties and relationships to course and instructors.