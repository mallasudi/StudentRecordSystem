using System.ComponentModel.DataAnnotations;

namespace StudentRecordSystem.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public int DurationYears { get; set; }

        public List<Module> Modules { get; set; }
        public List<Enrollment> Enrollments { get; set; }
    }
}