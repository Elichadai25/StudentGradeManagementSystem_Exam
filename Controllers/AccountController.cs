using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using StudentGradeManagementSystem.Data;
using StudentGradeManagementSystem.Models;
using System.Security.Claims;


namespace StudentGradeManagementSystem.Controllers
{
    
    public class AccountController : Controller
    {
        private readonly DbConnectionFactory _dbFactory;

        public AccountController(DbConnectionFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(User user)
        {
            if (!ModelState.IsValid)
                return View(user);

            using var connection = _dbFactory.CreateConnection();
            await connection.OpenAsync();

            string checkSql = @"SELECT COUNT(*) FROM users
                        WHERE Username = @Username OR Email = @Email";

            using var checkCommand = new MySqlCommand(checkSql, connection);
            checkCommand.Parameters.AddWithValue("@Username", user.Username);
            checkCommand.Parameters.AddWithValue("@Email", user.Email);

            int exists = Convert.ToInt32(await checkCommand.ExecuteScalarAsync());

            if (exists > 0)
            {
                ViewBag.Error = "Username or email already exists.";
                return View(user);
            }

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(user.Password);

            string sql = @"INSERT INTO users (Username, Email, PasswordHash)
                   VALUES (@Username, @Email, @PasswordHash)";

            using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Username", user.Username);
            command.Parameters.AddWithValue("@Email", user.Email);
            command.Parameters.AddWithValue("@PasswordHash", passwordHash);

            await command.ExecuteNonQueryAsync();

            TempData["Success"] = "Account created successfully. Please log in.";

            return RedirectToAction("Login");
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            using var connection = _dbFactory.CreateConnection();
            await connection.OpenAsync();

            string sql = @"SELECT UserID, Username, PasswordHash
                           FROM users
                           WHERE Username = @Username";

            using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Username", username);

            using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
            {
                ViewBag.Error = "Invalid username or password.";
                return View();
            }

            int userId = reader.GetInt32(reader.GetOrdinal("UserID"));
            string storedUsername = reader.GetString(reader.GetOrdinal("Username"));
            string storedHash = reader.GetString(reader.GetOrdinal("PasswordHash"));
            if (!BCrypt.Net.BCrypt.Verify(password, storedHash))
            {
                ViewBag.Error = "Invalid username or password.";
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Name, storedUsername)
            };

            var identity = new ClaimsIdentity(
                claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return RedirectToAction("Index", "Home");
        }

         [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login");
        }
    }
}
