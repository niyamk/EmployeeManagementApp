using Microsoft.AspNetCore.Mvc;
using EmployeeManagementApp.Models;
using EmployeeManagementApp.Extensions; // Import our extension method namespace
using System.Collections.Generic;
using System.Linq;

namespace EmployeeManagementApp.Controllers
{
    public class HomeController : Controller
    {
        // Mock data source
        private readonly List<Employee> _employees;

        public HomeController()
        {
            _employees = new List<Employee>
            {
                new Manager { Id = 1, FirstName = "Aditi", LastName = "Sharma", Department = "IT", DateOfJoining = new DateTime(2015, 5, 20), TeamSize = 12 },
                new Clerk { Id = 2, FirstName = "Raj", MiddleName = "Kumar", LastName = "Verma", Department = "HR", DateOfJoining = new DateTime(2022, 1, 15), DeskNumber = "A101" },
                new Clerk { Id = 3, FirstName = "Priya", LastName = "Singh", Department = "Finance", DateOfJoining = new DateTime(2023, 3, 10), DeskNumber = "B204" },
                new Manager { Id = 4, FirstName = "Amit", LastName = "Patel", Department = "Finance", DateOfJoining = new DateTime(2018, 11, 5), TeamSize = 8 },
                new Clerk { Id = 5, FirstName = "Sunita", LastName = "Gupta", Department = "IT", DateOfJoining = new DateTime(2024, 6, 1), DeskNumber = "C305" },
                new Clerk { Id = 6, FirstName = "Vikram", LastName = "Rathod", Department = "HR", DateOfJoining = new DateTime(2021, 8, 22), DeskNumber = "A102" },
                new Manager { Id = 7, FirstName = "Neha", MiddleName = "Rani", LastName = "Joshi", Department = "Marketing", DateOfJoining = new DateTime(2019, 2, 14), TeamSize = 10 },
                new Clerk { Id = 8, FirstName = "Sanjay", LastName = "Mehta", Department = "Marketing", DateOfJoining = new DateTime(2023, 9, 30), DeskNumber = "D401" },
                new Manager { Id = 9, FirstName = "Kavita", LastName = "Desai", Department = "HR", DateOfJoining = new DateTime(2016, 7, 19), TeamSize = 15 },
                new Clerk { Id = 10, FirstName = "Arun", LastName = "Kumar", Department = "IT", DateOfJoining = new DateTime(2020, 12, 12), DeskNumber = "C306" }
            };
        }

        public IActionResult Index()
        {
            // --- Requirement: Time-based Greeting & Background ---
            var hour = DateTime.Now.Hour;
            string greeting;
            string officeImage;

            if (hour >= 5 && hour < 12) {
                greeting = "Good Morning!";
                officeImage = "/images/morning.jpeg"; // You need to add these images
            } else if (hour >= 12 && hour < 17) {
                greeting = "Good Afternoon!";
                officeImage = "/images/afternoon.webp";
            } else {
                greeting = "Good Evening!";
                officeImage = "/images/evening.jpeg";
            }
            ViewData["Greeting"] = greeting;
            ViewData["BackgroundImage"] = officeImage;

            // --- Requirement: Use Cookies to store last login ---
            Response.Cookies.Append("LastLoginTime", DateTime.Now.ToString("F"));

            // --- Requirement: Use Session to store employee ID ---
            HttpContext.Session.SetString("CurrentEmployeeId", "2"); // Storing Raj's ID as an example

            return View();
        }

        // --- Requirement: Show 10 employees, use Query String for filter ---
        public IActionResult Welcome(string department) // 'department' comes from the query string
        {
            IEnumerable<Employee> filteredEmployees = _employees;

            if (!string.IsNullOrEmpty(department))
            {
                filteredEmployees = _employees.Where(e => e.Department.Equals(department, StringComparison.OrdinalIgnoreCase));
            }

            return View(filteredEmployees);
        }


        // --- Requirement: Display company overview in MyView ---
        public IActionResult MyView()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}