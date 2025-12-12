using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace MyWebApp.Pages.Customers
{
    public class Create : PageModel
    {
        [BindProperty, Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = "";

        [BindProperty, Required(ErrorMessage = "Email is required"), EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; } = "";

        public void OnGet()
        {
        }

        public string ErrorMessage { get; set; } = "";

        public void OnPost()
        {
            if (!ModelState.IsValid)
            {
                return;
            }

            try
            {
                string connectionString = "Server=localhost;Database=dbdotnet;User=root;Password=;";
                using (var connection = new MySqlConnector.MySqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "INSERT INTO Customers (Name, Email, CreateAt) VALUES (@Name, @Email, @CreateAt)";
                    using (var command = new MySqlConnector.MySqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Name", Name);
                        command.Parameters.AddWithValue("@Email", Email);
                        command.Parameters.AddWithValue("@CreateAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error: " + ex.Message;
                return;
            }

            Response.Redirect("/Customers/Index");
        }
    }
}