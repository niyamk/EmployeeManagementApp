using EmployeeManagementApp.Models;

namespace EmployeeManagementApp.Extensions
{
    // Must be a static class
    public static class EmployeeExtensions
    {
        // The 'this' keyword makes it an extension method for the Employee class
        public static int CalculateYearsOfExperience(this Employee employee)
        {
            if (employee.DateOfJoining > DateTime.Now)
            {
                return 0;
            }
            var timespan = DateTime.Now - employee.DateOfJoining;
            // Calculate total years, rounding down
            return (int)(timespan.TotalDays / 365.25);
        }
    }
}