namespace EmployeeManagementApp.Models
{
    public class Clerk : Employee
    {
        public string DeskNumber { get; set; }
        public override string Designation { get; protected set; } = "Clerk";
    }
}