using System.ComponentModel.DataAnnotations;

namespace StudentRecordSystem.Models
{
    public class Instructor
    {
        [Key]
        public int Id { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string Email { get; set; }
        public DateTime HireDate { get; set; }

        public List<ModuleInstructor> ModuleInstructors { get; set; }
    }
}