using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace MyWebApp.Pages.Customers
{
    public class Delete : PageModel
    {
        public void OnGet(int Id)
        {
            deleteCustomer(Id);
            Response.Redirect("/Customers/Index");
        }

        public void OnPost(int Id)
        {
            deleteCustomer(Id);
            Response.Redirect("/Customers/Index");
        }

        private void deleteCustomer(int Id)
        {
            try
            {
                string connectionString = "Server=localhost;Database=dbdotnet;User=root;Password=;";
                using (var connection = new MySqlConnector.MySqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "DELETE FROM Customers WHERE Id = @Id";
                    using (var command = new MySqlConnector.MySqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Id", Id);
                        command.ExecuteNonQuery();
                    }
                }
            } catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}