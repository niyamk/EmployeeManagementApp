using EmployeeManagementApp.Models;

namespace EmployeeManagementApp.Extensions;

public static class EmployeeExtensions
{
    public static int CalculateYearsOfExperience(this Employee employee)
    {
        if (employee.HireDate > DateTime.Now)
        {
            return 0;
        }
        
        var years = DateTime.Now.Year - employee.HireDate.Year;
        
        // Adjust for cases where the anniversary hasn't happened yet this year
        if (employee.HireDate.Date > DateTime.Now.Date.AddYears(-years))
        {
            years--;
        }

        return years;
    }
}