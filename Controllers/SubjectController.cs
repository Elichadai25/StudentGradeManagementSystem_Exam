using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using StudentGradeManagementSystem.Data;
using StudentGradeManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
namespace StudentGradeManagementSystem.Controllers

{
    [Authorize]
    public class SubjectController: Controller
    {
        private readonly DbConnectionFactory _dbFactory;

        public SubjectController(DbConnectionFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }
        // Display all subjects
        public async Task<IActionResult> Index()
        {
            List<Subject> subjects = new List<Subject>();

            using var connection = _dbFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"SELECT SubjectID, SubjectCode, SubjectName, Credits
                     FROM Subjects";

            using var command = new MySqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                subjects.Add(new Subject
                {
                    SubjectID = reader.GetInt32(reader.GetOrdinal("SubjectID")),
                    SubjectCode = reader.GetString(reader.GetOrdinal("SubjectCode")),
                    SubjectName = reader.GetString(reader.GetOrdinal("SubjectName")),
                    Credits = reader.GetInt32(reader.GetOrdinal("Credits"))
                });
            }

            return View(subjects);
        }
        // Display the subject registration form
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Save a new subject
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Subject subject)
        {
            if (!ModelState.IsValid)
            {
                return View(subject);
            }

            try
            {
                using var connection = _dbFactory.CreateConnection();
                await connection.OpenAsync();

                string query = @"INSERT INTO Subjects
                         (SubjectCode, SubjectName, Credits)
                         VALUES
                         (@SubjectCode, @SubjectName, @Credits)";

                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@SubjectCode", subject.SubjectCode);
                command.Parameters.AddWithValue("@SubjectName", subject.SubjectName);
                command.Parameters.AddWithValue("@Credits", subject.Credits);

                await command.ExecuteNonQueryAsync();

                TempData["Success"] = "Subject added successfully!";

                return RedirectToAction("Index");
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                ModelState.AddModelError(
                    "SubjectCode",
                    "This subject code already exists.");

                return View(subject);
            }
        }
        // Display the subject editing form
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            using var connection = _dbFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"SELECT SubjectID, SubjectCode, SubjectName, Credits
                     FROM Subjects
                     WHERE SubjectID = @SubjectID";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@SubjectID", id);

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                Subject subject = new Subject
                {
                    SubjectID = reader.GetInt32(reader.GetOrdinal("SubjectID")),
                    SubjectCode = reader.GetString(reader.GetOrdinal("SubjectCode")),
                    SubjectName = reader.GetString(reader.GetOrdinal("SubjectName")),
                    Credits = reader.GetInt32(reader.GetOrdinal("Credits"))
                };

                return View(subject);
            }

            return NotFound();
        }

        // Save the updated subject
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Subject subject)
        {
            if (id != subject.SubjectID)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(subject);
            }

            try
            {
                using var connection = _dbFactory.CreateConnection();
                await connection.OpenAsync();

                string query = @"UPDATE Subjects
                         SET SubjectCode = @SubjectCode,
                             SubjectName = @SubjectName,
                             Credits = @Credits
                         WHERE SubjectID = @SubjectID";

                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@SubjectCode", subject.SubjectCode);
                command.Parameters.AddWithValue("@SubjectName", subject.SubjectName);
                command.Parameters.AddWithValue("@Credits", subject.Credits);
                command.Parameters.AddWithValue("@SubjectID", subject.SubjectID);

                await command.ExecuteNonQueryAsync();

                TempData["Success"] = "Subject updated successfully!";

                return RedirectToAction("Index");
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                ModelState.AddModelError(
                    "SubjectCode",
                    "This subject code already exists.");

                return View(subject);
            }
        }
        // Display subject deletion confirmation
[HttpGet]
public async Task<IActionResult> Delete(int id)
        {
            using var connection = _dbFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"SELECT SubjectID, SubjectCode, SubjectName, Credits
                     FROM Subjects
                     WHERE SubjectID = @SubjectID";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@SubjectID", id);

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                Subject subject = new Subject
                {
                    SubjectID = reader.GetInt32(reader.GetOrdinal("SubjectID")),
                    SubjectCode = reader.GetString(reader.GetOrdinal("SubjectCode")),
                    SubjectName = reader.GetString(reader.GetOrdinal("SubjectName")),
                    Credits = reader.GetInt32(reader.GetOrdinal("Credits"))
                };

                return View(subject);
            }

            return NotFound();
        }

        // Delete the subject
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                using var connection = _dbFactory.CreateConnection();
                await connection.OpenAsync();

                string query = "DELETE FROM Subjects WHERE SubjectID = @SubjectID";

                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@SubjectID", id);

                await command.ExecuteNonQueryAsync();

                TempData["Success"] = "Subject deleted successfully!";
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                TempData["Error"] =
                    "This subject cannot be deleted because it has marks recorded for students.";
            }

            return RedirectToAction("Index");
        }
    }
}
