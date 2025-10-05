using System.Threading.Tasks;
using System.Collections.Generic;

namespace EmployeeManagementApp.Services
{
    public class CurrencyService
    {
        // Demonstrates an async method
        public async Task<Dictionary<string, decimal>> GetSalaryConversionRatesAsync()
        {
            // Simulate a network delay of 1.5 seconds
            await Task.Delay(1500);

            // Return hardcoded data as if from an API
            return new Dictionary<string, decimal>
            {
                { "USD", 0.012m },
                { "EUR", 0.011m },
                { "GBP", 0.0095m }
            };
        }
    }
}