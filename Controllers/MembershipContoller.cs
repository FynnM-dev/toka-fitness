using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using toka_fitness.Models;

namespace toka_fitness.Controllers
{
    public class MembershipController : Controller
    {
        private readonly string connectionString;

        public MembershipController(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection"); // Get the connection string from appsettings.json
        }

        public IActionResult Index()
        {
            try
            {
                var memberships = new List<MembershipModel>();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM Memberships";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                memberships.Add(new MembershipModel
                                {
                                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                                    Name = reader.GetString(reader.GetOrdinal("Name")),
                                    Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                                    Description = reader.GetString(reader.GetOrdinal("Description")),
                                });
                            }
                        }
                    }
                    return View(memberships);
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error getting prducts, please try again or contact support";
                Console.WriteLine($"Error getting memberships: {ex.Message}");
                return View();
            }

        }
    }
}