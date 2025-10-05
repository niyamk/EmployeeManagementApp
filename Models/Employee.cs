using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementApp.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required]
        public string FirstName { get; set; }

        // The '?' makes the MiddleName property nullable
        public string? MiddleName { get; set; }

        [Required]
        public string LastName { get; set; }

        public string Department { get; set; }
        public DateTime DateOfJoining { get; set; }

        // This property will be set by the derived classes
        public virtual string Designation { get; protected set; } = "Employee";
    }
}