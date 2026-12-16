using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using StudentGradeManagementSystem.Data;
using StudentGradeManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;

namespace StudentGradeManagementSystem.Controllers
{
    [Authorize]
    public class StudentController : Controller
    {
        private readonly DbConnectionFactory _dbFactory;

        public StudentController(DbConnectionFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public async Task<IActionResult> Index()
        {
            List<Student> students = new List<Student>();

            using var connection = _dbFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"SELECT StudentID, RegistrationNumber,
                                    FirstName, LastName, Gender, Email, Phone
                             FROM Students";

            using var command = new MySqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                students.Add(new Student
                {
                    StudentID = reader.GetInt32(reader.GetOrdinal("StudentID")),

                    RegistrationNumber = reader.GetString(reader.GetOrdinal("RegistrationNumber")),

                    FirstName = reader.GetString(reader.GetOrdinal("FirstName")),

                    LastName = reader.GetString(reader.GetOrdinal("LastName")),

                    Gender = reader.IsDBNull(reader.GetOrdinal("Gender"))
                        ? null : reader.GetString(reader.GetOrdinal("Gender")),

                    Email = reader.IsDBNull(reader.GetOrdinal("Email"))
                        ? null : reader.GetString(reader.GetOrdinal("Email")),

                    Phone = reader.IsDBNull(reader.GetOrdinal("Phone"))
                        ? null : reader.GetString(reader.GetOrdinal("Phone"))
                });
            }

            return View(students);
        }
        // Display the student registration form
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Save a new student
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student)
        {
            if (!ModelState.IsValid)
            {
                return View(student);
            }

            try
            {
                using var connection = _dbFactory.CreateConnection();
                await connection.OpenAsync();

                string query = @"INSERT INTO Students
                         (RegistrationNumber, FirstName, LastName,
                          Gender, Email, Phone)
                         VALUES
                         (@RegistrationNumber, @FirstName, @LastName,
                          @Gender, @Email, @Phone)";

                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue(
                    "@RegistrationNumber", student.RegistrationNumber);

                command.Parameters.AddWithValue(
                    "@FirstName", student.FirstName);

                command.Parameters.AddWithValue(
                    "@LastName", student.LastName);

                command.Parameters.AddWithValue(
                    "@Gender", (object?)student.Gender ?? DBNull.Value);

                command.Parameters.AddWithValue(
                    "@Email", (object?)student.Email ?? DBNull.Value);

                command.Parameters.AddWithValue(
                    "@Phone", (object?)student.Phone ?? DBNull.Value);

                await command.ExecuteNonQueryAsync();

                TempData["Success"] = "Student registered successfully!";

                return RedirectToAction("Index");
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                ModelState.AddModelError(
                    "RegistrationNumber",
                    "This registration number or email already exists.");

                return View(student);
            }
        }
        // Display the edit student form
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            using var connection = _dbFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"SELECT StudentID, RegistrationNumber,
                            FirstName, LastName, Gender, Email, Phone
                     FROM Students
                     WHERE StudentID = @StudentID";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@StudentID", id);

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                Student student = new Student
                {
                    StudentID = reader.GetInt32(reader.GetOrdinal("StudentID")),
                    RegistrationNumber = reader.GetString(reader.GetOrdinal("RegistrationNumber")),
                    FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                    LastName = reader.GetString(reader.GetOrdinal("LastName")),
                    Gender = reader.IsDBNull(reader.GetOrdinal("Gender")) ? null : reader.GetString(reader.GetOrdinal("Gender")),
                    Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                    Phone = reader.IsDBNull(reader.GetOrdinal("Phone")) ? null : reader.GetString(reader.GetOrdinal("Phone"))
                };

                return View(student);
            }

            return NotFound();
        }
        // Save updated student information
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Student student)
        {
            if (id != student.StudentID)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(student);
            }

            try
            {
                using var connection = _dbFactory.CreateConnection();
                await connection.OpenAsync();

                string query = @"UPDATE Students
                         SET RegistrationNumber = @RegistrationNumber,
                             FirstName = @FirstName,
                             LastName = @LastName,
                             Gender = @Gender,
                             Email = @Email,
                             Phone = @Phone
                         WHERE StudentID = @StudentID";

                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@RegistrationNumber", student.RegistrationNumber);
                command.Parameters.AddWithValue("@FirstName", student.FirstName);
                command.Parameters.AddWithValue("@LastName", student.LastName);
                command.Parameters.AddWithValue("@Gender", (object?)student.Gender ?? DBNull.Value);
                command.Parameters.AddWithValue("@Email", (object?)student.Email ?? DBNull.Value);
                command.Parameters.AddWithValue("@Phone", (object?)student.Phone ?? DBNull.Value);
                command.Parameters.AddWithValue("@StudentID", student.StudentID);

                await command.ExecuteNonQueryAsync();

                TempData["Success"] = "Student updated successfully!";

                return RedirectToAction("Index");
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                ModelState.AddModelError(
                    "RegistrationNumber",
                    "This registration number or email already exists.");

                return View(student);
            }
        }
        // Display delete confirmation page
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            using var connection = _dbFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"SELECT StudentID, RegistrationNumber,
                            FirstName, LastName, Gender, Email, Phone
                     FROM Students
                     WHERE StudentID = @StudentID";

            using var command = new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@StudentID", id);

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                Student student = new Student
                {
                    StudentID = reader.GetInt32(reader.GetOrdinal("StudentID")),
                    RegistrationNumber = reader.GetString(reader.GetOrdinal("RegistrationNumber")),
                    FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                    LastName = reader.GetString(reader.GetOrdinal("LastName")),
                    Gender = reader.IsDBNull(reader.GetOrdinal("Gender")) ? null : reader.GetString(reader.GetOrdinal("Gender")),
                    Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                    Phone = reader.IsDBNull(reader.GetOrdinal("Phone")) ? null : reader.GetString(reader.GetOrdinal("Phone"))
                };

                return View(student);
            }

            return NotFound();
        }
        // Delete student from database
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                using var connection = _dbFactory.CreateConnection();
                await connection.OpenAsync();

                string query = "DELETE FROM Students WHERE StudentID = @StudentID";

                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@StudentID", id);

                int rowsAffected = await command.ExecuteNonQueryAsync();

                if (rowsAffected > 0)
                {
                    TempData["Success"] = "Student deleted successfully!";
                }
                else
                {
                    TempData["Error"] = "Student not found.";
                }
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                TempData["Error"] =
                    "This student cannot be deleted because they have existing marks. Delete the related marks first if removal is necessary.";
            }

            return RedirectToAction("Index");
        }
    }

}
