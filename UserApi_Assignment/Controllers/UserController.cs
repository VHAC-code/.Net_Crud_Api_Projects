using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using UserApi_MySql_ADONet.Models;

namespace UserApi_MySql_ADONet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IConfiguration _config;

        public UserController(IConfiguration config)
        {
            _config = config;
        }

        [HttpPost]
        public IActionResult Create(User user)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            using MySqlConnection con =
                new MySqlConnection(_config.GetConnectionString("MySqlConnection"));

            string query = @"INSERT INTO Users
                            (Id, Name, DateOfBirth, DateOfJoining, Salary, Dept, Password)
                            VALUES
                            (@Id,@Name,@DOB,@DOJ,@Salary,@Dept,@Password)";

            MySqlCommand cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Id", user.Id);
            cmd.Parameters.AddWithValue("@Name", user.Name);
            cmd.Parameters.AddWithValue("@DOB", user.DateOfBirth);
            cmd.Parameters.AddWithValue("@DOJ", user.DateOfJoining);
            cmd.Parameters.AddWithValue("@Salary", user.Salary ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Dept", user.Dept);
            cmd.Parameters.AddWithValue("@Password", user.Password);

            con.Open();
            cmd.ExecuteNonQuery();

            return Ok("User created successfully");
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            List<User> users = new List<User>();

            using MySqlConnection con =
                new MySqlConnection(_config.GetConnectionString("MySqlConnection"));

            string query = "SELECT * FROM Users";

            MySqlCommand cmd = new MySqlCommand(query, con);

            con.Open();

            using MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                User u = new User();

                u.Id = Convert.ToInt32(reader["Id"]);
                u.Name = reader["Name"].ToString();
                u.DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]);
                u.DateOfJoining = Convert.ToDateTime(reader["DateOfJoining"]);
                u.Salary = reader["Salary"] == DBNull.Value
                            ? null
                            : Convert.ToDecimal(reader["Salary"]);
                u.Dept = reader["Dept"].ToString();
                u.Password = reader["Password"].ToString();

                users.Add(u);
            }

            return Ok(users);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            User user = null;

            using MySqlConnection con =
                new MySqlConnection(_config.GetConnectionString("MySqlConnection"));

            string query = "SELECT * FROM Users WHERE Id = @Id";

            MySqlCommand cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Id", id);

            con.Open();

            using MySqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                user = new User
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Name = reader["Name"].ToString(),
                    DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]),
                    DateOfJoining = Convert.ToDateTime(reader["DateOfJoining"]),
                    Salary = reader["Salary"] == DBNull.Value
                                ? null
                                : Convert.ToDecimal(reader["Salary"]),
                    Dept = reader["Dept"].ToString(),
                    Password = reader["Password"].ToString()
                };
            }

            if (user == null)
                return NotFound($"User with Id {id} not found");

            return Ok(user);
        }


        [HttpPut("{id}")]
        public IActionResult Update(int id, User user)
        {
            if (id != user.Id)
                return BadRequest("ID in URL and body must match");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            using MySqlConnection con =
                new MySqlConnection(_config.GetConnectionString("MySqlConnection"));

            string checkQuery = "SELECT COUNT(*) FROM Users WHERE Id = @Id";
            MySqlCommand checkCmd = new MySqlCommand(checkQuery, con);
            checkCmd.Parameters.AddWithValue("@Id", id);

            con.Open();
            int count = Convert.ToInt32(checkCmd.ExecuteScalar());

            if (count == 0)
                return NotFound($"User with Id {id} not found");

            string updateQuery = @"UPDATE Users SET
                            Name=@Name,
                            DateOfBirth=@DOB,
                            DateOfJoining=@DOJ,
                            Salary=@Salary,
                            Dept=@Dept,
                            Password=@Password
                           WHERE Id=@Id";

            MySqlCommand cmd = new MySqlCommand(updateQuery, con);
            cmd.Parameters.AddWithValue("@Id", user.Id);
            cmd.Parameters.AddWithValue("@Name", user.Name);
            cmd.Parameters.AddWithValue("@DOB", user.DateOfBirth);
            cmd.Parameters.AddWithValue("@DOJ", user.DateOfJoining);
            cmd.Parameters.AddWithValue("@Salary", user.Salary ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Dept", user.Dept);
            cmd.Parameters.AddWithValue("@Password", user.Password);

            cmd.ExecuteNonQuery();

            return Ok("User updated successfully");
        }


        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            using MySqlConnection con =
                new MySqlConnection(_config.GetConnectionString("MySqlConnection"));

            // Step 1: Check if user exists
            string checkQuery = "SELECT COUNT(*) FROM Users WHERE Id = @Id";
            MySqlCommand checkCmd = new MySqlCommand(checkQuery, con);
            checkCmd.Parameters.AddWithValue("@Id", id);

            con.Open();
            int count = Convert.ToInt32(checkCmd.ExecuteScalar());

            if (count == 0)
                return NotFound($"User with Id {id} not found");

            // Step 2: Delete user
            string deleteQuery = "DELETE FROM Users WHERE Id = @Id";
            MySqlCommand deleteCmd = new MySqlCommand(deleteQuery, con);
            deleteCmd.Parameters.AddWithValue("@Id", id);

            deleteCmd.ExecuteNonQuery();

            return Ok($"User with Id {id} deleted successfully");
        }



    }
}
