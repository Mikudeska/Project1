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
    public class Edit : PageModel
    {
        [BindProperty]
        public int Id { get; set; }

        [BindProperty, Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = "";

        [BindProperty, Required(ErrorMessage = "Email is required"), EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; } = "";

        public string ErrorMessage { get; set; } = "";

        public void OnGet(int Id)
        {
            try
            {
                string connectionString = "Server=localhost;Database=dbdotnet;User=root;Password=;";
                using (var connection = new MySqlConnector.MySqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "SELECT * FROM Customers WHERE Id = @Id";
                    using (var command = new MySqlConnector.MySqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Id", Id);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                this.Id = Convert.ToInt32(reader["Id"]);
                                Name = reader["Name"].ToString() ?? "";
                                Email = reader["Email"].ToString() ?? "";
                            }
                            else
                            {
                                Response.Redirect("/Customers/Index");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error: " + ex.Message;
            }
        }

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
                    string sql = "UPDATE Customers SET Name = @Name, Email = @Email WHERE Id = @Id";
                    using (var command = new MySqlConnector.MySqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Name", Name);
                        command.Parameters.AddWithValue("@Email", Email);
                        command.Parameters.AddWithValue("@Id", Id);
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