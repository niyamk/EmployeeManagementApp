namespace EmployeeManagementApp.Models
{
    public class Manager : Employee
    {
        public int TeamSize { get; set; }
        public override string Designation { get; protected set; } = "Manager";
    }
}