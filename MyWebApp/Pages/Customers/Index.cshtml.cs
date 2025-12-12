using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using MySqlConnector;

namespace MyWebApp.Pages.Customers
{
    public class Index : PageModel
    {
        public List<CustomersInfo> CustomersList { get; set; } = [];

        public void OnGet()
        {
            try
            {
                string connectionString = "Server=localhost;Database=dbdotnet;User=root;Password=;";
                using (var connection = new MySqlConnection(connectionString)) 
                {
                    connection.Open();
                    string sql = "SELECT * FROM Customers";
                    using (var command = new MySqlCommand(sql, connection)) 
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                CustomersInfo customer = new CustomersInfo()
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    Name = reader["Name"].ToString() ?? "",
                                    Email = reader["Email"].ToString() ?? "",
                                    CreateAt = reader["CreateAt"].ToString() ?? ""
                                };
                                CustomersList.Add(customer);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }

    public class CustomersInfo {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";

        public string CreateAt { get; set; } = "";
    }
}