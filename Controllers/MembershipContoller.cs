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

        // This action result returns the list of the currently available memberships for the user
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
            catch (Exception ex) // Log the error and tell the user an error has occurred
            {
                ViewBag.ErrorMessage = "Error getting memberships, please try again or contact support";
                Console.WriteLine($"Error getting memberships: {ex.Message}");
                return View();
            }

        }
        // This action result returns the list of memberships for an admin to view
        public IActionResult Manage()
        {
            if (HttpContext.Session.GetString("IsAdmin") == "True") // Only allow admins to create new memberships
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
                catch (Exception ex) // Log the error and tell the user an error has occurred
                {
                    ViewBag.ErrorMessage = "Error getting memberships, please try again or contact support";
                    Console.WriteLine($"Error getting memberships: {ex.Message}");
                    return View();
                }
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        // This action result returns the create membership view if the user is an admin
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("IsAdmin") == "True") // Only allow admins to create new memberships
            {
                return View();
            }
            else
            {
                return RedirectToAction("Index", "Home");

            }
        }
        // This action result returns the edit membership view with the membership details if the user is an admin
        public IActionResult Edit(int Id)
        {
            if (HttpContext.Session.GetString("IsAdmin") == "True") // Only allow admins to edit memberships
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        string query = "SELECT * FROM Memberships WHERE Id=@Id";
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@Id", Id);

                            using (SqlDataReader reader = command.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    var membership = new MembershipModel
                                    {
                                        Id = (int)reader["id"],
                                        Name = (string)reader["name"],
                                        Price = (decimal)reader["price"],
                                        Description = (string)reader["description"]

                                    };
                                    return View(membership);
                                }
                                else
                                {
                                    return NotFound();
                                }
                            }

                        }
                    }
                }
                catch (Exception ex) // Log the error and tell the user an error has occurred
                {
                    Console.WriteLine($"Error getting membership: {ex.Message}");
                    TempData["Error"] = "Error getting membership, please try again or contact support";
                    return View();
                }

            }
            else
            {
                return RedirectToAction("Index", "Home");

            }
        }
        // This action result saves the users edits to the database
        [HttpPost]
        public IActionResult SaveChanges(MembershipModel Model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    TempData["Error"] = "There was one or more invalid inputs, please try again";
                    return View("Edit", Model);
                }
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "UPDATE [Memberships] SET Name=@Name, Price=@Price, Description=@Description WHERE Id=@Id";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {

                        command.Parameters.AddWithValue("@Id", Model.Id);

                        command.Parameters.AddWithValue("@Name", Model.Name);
                        command.Parameters.AddWithValue("@Price", Model.Price);
                        command.Parameters.AddWithValue("@Description", Model.Description);

                        connection.Open();
                        command.ExecuteNonQuery();
                    }   
                    TempData["Success"] = $"Successfully updated membership: {Model.Name}";
                    return RedirectToAction("Manage");
                }
            }
            catch (Exception ex) // Log the error and tell the user an error has occurred
            {
                Console.WriteLine($"Error editing membership: {ex.Message}");
                TempData["Error"] = "Error editing membership, please try again or contact support";
                return RedirectToAction("Manage");
            }

        }

        // This action result creates a membership using an admins inputs
        [HttpPost]
        public IActionResult CreateMembership(MembershipModel Model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    TempData["Error"] = "There was one or more invalid inputs, please try again";
                    return View("Create", Model);
                }
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Check if the user is entering a unique membership name
                    string checkQuery = "SELECT * FROM [Memberships] WHERE Name = @Name";

                    bool nameExists;

                    using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@Name", Model.Name);

                        using (SqlDataReader reader = checkCommand.ExecuteReader())
                        {
                            nameExists = reader.Read();
                        }
                        if (nameExists) // If there is a membership with the same name as the input reject it
                        {
                            TempData["Error"] = $"There is already a membership with the name {Model.Name}, please try again with a different name";
                            return View("Create", Model);
                        }
                        else
                        {
                            string query = "INSERT INTO Memberships (Name, Price, Description) VALUES (@Name, @Price, @Description)";

                            using (SqlCommand command = new SqlCommand(query, connection))
                            {
                                command.Parameters.AddWithValue("@Name", Model.Name);
                                command.Parameters.AddWithValue("@Price", Model.Price);
                                command.Parameters.AddWithValue("@Description", Model.Description);

                                command.ExecuteNonQuery();
                            }
                        }
                        TempData["Success"] = $"Successfully added {Model.Name} to the memberships";
                        return RedirectToAction("Manage");
                    }
                }
            }
            catch (Exception ex) // Log the error and tell the user an error has occurred
            {
                Console.WriteLine($"Error creating a membership: {ex.Message}");
                TempData["Error"] = "Error creating membership, please try again or contact support";
                return RedirectToAction("Manage");
            }
        }
        // This action result deletes a specified membership by checking which Membership Id to remove
        [HttpPost]
        public IActionResult DeleteMembership(MembershipModel Model, int Id, string membershipName)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string deleteQuery = "DELETE FROM [Memberships] WHERE Id=@Id";
                    using (SqlCommand deleteCommand = new SqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@Id", Id);

                        connection.Open();
                        deleteCommand.ExecuteNonQuery();
                    }
                }

                TempData["Success"] = $"Successfully deleted the membership";
                return RedirectToAction("Manage");
            }

            catch (Exception ex) // Log the error and tell the user an error has occurred
            {
                Console.WriteLine($"Error deleting membership: {ex.Message}");
                TempData["Error"] = "Error deleting a membership, please try again or contact support";
                return RedirectToAction("Manage");
            }
        }
    }
}
