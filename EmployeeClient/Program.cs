using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }= string.Empty;
    public string Department { get; set; }= string.Empty;
    public string MobileNo { get; set; }=  string.Empty;
    public string Email { get; set; }= string.Empty;   

}
public class Program

{
    private static readonly HttpClient client = new HttpClient();
    static async Task Main(string[] args)

    {
        client.BaseAddress = new Uri("https://localhost:7123/"); 

        Console.WriteLine("Employee API Client");
        try

        {
            Console.WriteLine("\nFetching all employees...");

            List<Employee> employees = await client.GetFromJsonAsync<List<Employee>>("api/Employees");

            if (employees != null)
            {
                foreach (var emp in employees)
                {
                    Console.WriteLine(emp);
                }
            }

            Console.WriteLine("\nAdding a new employee...");

            var newEmployee = new Employee { Name = "Geeta Iyer", Department = "Finance", MobileNo = "9988776655", Email = "geeta.i@example.com" };

            HttpResponseMessage response = await client.PostAsJsonAsync("api/Employees", newEmployee);

            response.EnsureSuccessStatusCode();

            Employee createdEmployee = await response.Content.ReadFromJsonAsync<Employee>();

            Console.WriteLine($"Added: {createdEmployee}");


            Console.WriteLine("\nUpdating employee with ID 2...");

            var updatedEmployee = new Employee { Id = 2, Name = "Priya Sharma (Mehta)", Department = "HR", MobileNo = "9876543211", Email = "priya.s@example.com" };

            response = await client.PutAsJsonAsync("api/Employees/2", updatedEmployee);
            response.EnsureSuccessStatusCode();
            Console.WriteLine("Employee 2 updated successfully.");
            Console.WriteLine("\nUpdating email for employee with ID 3 (PATCH)...");
            var patchContent = new StringContent(JsonSerializer.Serialize("raj.patel.new@example.com"), Encoding.UTF8, "application/json");
            response.EnsureSuccessStatusCode();
            Employee patchedEmployee = await response.Content.ReadFromJsonAsync<Employee>();
            Console.WriteLine($"Patched Email: {patchedEmployee}");
            Console.WriteLine("\nDeleting employee with ID 1...");
            response = await client.DeleteAsync("api/Employees/1");
            response.EnsureSuccessStatusCode();
            Console.WriteLine("Employee 1 deleted successfully.");
            Console.WriteLine("\nFetching all employees after changes...");
            employees = await client.GetFromJsonAsync<List<Employee>>("api/Employees");
            if (employees != null)
            {
                foreach (var emp in employees)
                {
                    Console.WriteLine(emp);
                }
            }
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine("\nException Caught!");
            Console.WriteLine("Message: {0} ", e.Message);
        }
        Console.WriteLine("\nPress any key to exit.");
        Console.ReadKey();
    }
}
