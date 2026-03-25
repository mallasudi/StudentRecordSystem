using System.ComponentModel.DataAnnotations;

namespace StudentRecordSystem.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }

        public DateTime DateOfBirth { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

        public List<Enrollment> Enrollments { get; set; }
    }
}