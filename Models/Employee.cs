using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementApp.Models;

public class Employee
{
    public int Id { get; set; }

    [Required]
    public required string FirstName { get; set; }

    public string? MiddleName { get; set; } // Nullable middle name

    [Required]
    public required string LastName { get; set; }

    [Required]
    public required string Designation { get; set; }
    
    [Required]
    public required string Department { get; set; }

    public DateTime HireDate { get; set; }
}