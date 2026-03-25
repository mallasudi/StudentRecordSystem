using System.ComponentModel.DataAnnotations;

namespace StudentRecordSystem.Models
{
    public class ModuleInstructor
    {
        [Key]
        public int Id { get; set; }   // SAFE PRIMARY KEY

        public int ModuleId { get; set; }
        public Module Module { get; set; }

        public int InstructorId { get; set; }
        public Instructor Instructor { get; set; }
    }
}