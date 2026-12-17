
using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Text.Json;

class User
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Website { get; set; }
}

class Program
{
    static async Task Main(string[] args)
    {
        // Create HttpClient
        using (HttpClient client = new HttpClient())
        {
            try
            {
                // API URL
                string url = "https://jsonplaceholder.typicode.com/users";

                Console.WriteLine("Fetching data from REST API...\n");

                // Send GET Request
                HttpResponseMessage response =
                    await client.GetAsync(url);

                // Check response status
                response.EnsureSuccessStatusCode();

                // Read JSON response
                string json =
                    await response.Content.ReadAsStringAsync();

                // Convert JSON into C# objects
                List<User> users =
                    JsonSerializer.Deserialize<List<User>>(
                        json,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        }
                    );

                // Display users
                Console.WriteLine("===== USER DETAILS =====");

                foreach (User user in users)
                {
                    Console.WriteLine("\nID: " + user.Id);
                    Console.WriteLine("Name: " + user.Name);
                    Console.WriteLine("Username: " + user.Username);
                    Console.WriteLine("Email: " + user.Email);
                    Console.WriteLine("Phone: " + user.Phone);
                    Console.WriteLine("Website: " + user.Website);
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine("API Error: " + ex.Message);
            }
            catch (JsonException ex)
            {
                Console.WriteLine("JSON Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        Console.WriteLine("\nAPI request completed.");
    }
}
