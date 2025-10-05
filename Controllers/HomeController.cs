using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EmployeeManagementApp.Models;
using EmployeeManagementApp.Services; // Import the service

namespace EmployeeManagementApp.Controllers;

public class HomeController : Controller
{
    private readonly CurrencyService _currencyService;

    // Inject the async service via the constructor
    public HomeController(CurrencyService currencyService)
    {
        _currencyService = currencyService;
    }

    public async Task<IActionResult> Index()
    {
        // Feature: Time-based greeting
        var hour = DateTime.Now.Hour;
        if (hour < 12) {
            ViewBag.Greeting = "Good Morning!";
        } else if (hour < 17) {
            ViewBag.Greeting = "Good Afternoon!";
        } else {
            ViewBag.Greeting = "Good Evening!";
        }

        // Feature: Async method fetches salary conversion rates
        ViewBag.Rates = await _currencyService.GetSalaryConversionRatesAsync();

        // Read from Session and Cookie to display
        ViewBag.EmployeeId = HttpContext.Session.GetInt32("EmployeeId");
        ViewBag.LastLogin = Request.Cookies["LastLogin"];
        
        return View();
    }

    // Feature: Displays company overview in MyView
    public IActionResult MyView()
    {
        return View();
    }

    // Feature: Show 10 employees, with department filtering via Query String
    public IActionResult Welcome(string? department) // The 'department' parameter comes from the query string
    {
        var employees = new List<Employee>
        {
            new Manager { Id = 1, FirstName = "Aditya", LastName = "Sharma", Designation = "Project Manager", Department="Tech", HireDate = new DateTime(2015, 5, 20), TeamSize = 10 },
            new Clerk { Id = 2, FirstName = "Priya", LastName = "Patel", Designation = "Accountant", Department="Finance", HireDate = new DateTime(2018, 8, 15), DeskNumber = "A-101" },
            new Employee { Id = 3, FirstName = "Rohan", LastName = "Verma", Designation = "Software Engineer", Department="Tech", HireDate = new DateTime(2021, 2, 10) },
            new Employee { Id = 4, FirstName = "Sneha", LastName = "Gupta", Designation = "HR Specialist", Department="HR", HireDate = new DateTime(2019, 11, 5) },
            new Employee { Id = 5, FirstName = "Vikram", LastName = "Singh", Designation = "QA Tester", Department="Tech", HireDate = new DateTime(2022, 1, 30) },
            new Manager { Id = 6, FirstName = "Anjali", LastName = "Mehta", Designation = "HR Manager", Department="HR", HireDate = new DateTime(2014, 3, 12), TeamSize = 5 },
            new Employee { Id = 7, FirstName = "Karan", LastName = "Joshi", Designation = "Marketing Exec", Department="Marketing", HireDate = new DateTime(2020, 6, 22) },
            new Clerk { Id = 8, FirstName = "Meera", LastName = "Desai", Designation = "Finance Clerk", Department="Finance", HireDate = new DateTime(2023, 4, 18), DeskNumber = "A-105" },
            new Employee { Id = 9, FirstName = "Arjun", LastName = "Reddy", Designation = "DevOps Engineer", Department="Tech", HireDate = new DateTime(2017, 9, 1) },
            new Employee { Id = 10, FirstName = "Nisha", LastName = "Chopra", Designation = "Content Writer", Department="Marketing", HireDate = new DateTime(2021, 7, 14) },
        };

        // If a department is provided in the URL (e.g., /Home/Welcome?department=Tech), filter the list
        if (!string.IsNullOrEmpty(department))
        {
            var filteredEmployees = employees.Where(e => e.Department.Equals(department, StringComparison.OrdinalIgnoreCase)).ToList();
            return View(filteredEmployees);
        }

        return View(employees); // Return all employees if no filter is applied
    }

    // This action shows the login form
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    // This action handles the form submission
    [HttpPost]
    public IActionResult Login(int employeeId, string formToken)
    {
        // Feature: Use Cookies to store last login
        Response.Cookies.Append("LastLogin", DateTime.Now.ToString("g"));

        // Feature: Use Session for employee ID
        HttpContext.Session.SetInt32("EmployeeId", employeeId);
        
        // Here you would validate the formToken
        Console.WriteLine($"Received Form Token: {formToken}");

        return RedirectToAction("Index");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}