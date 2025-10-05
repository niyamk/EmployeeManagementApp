namespace EmployeeManagementApp.Services;

public class CurrencyService
{
    // This async method simulates fetching data from a web API
    public async Task<Dictionary<string, decimal>> GetSalaryConversionRatesAsync()
    {
        // Simulate a network delay of 1.5 seconds
        await Task.Delay(1500); 

        // Return dummy data
        var rates = new Dictionary<string, decimal>
        {
            { "USD", 1.00m },
            { "EUR", 0.92m },
            { "GBP", 0.79m },
            { "INR", 83.31m }
        };

        return rates;
    }
}