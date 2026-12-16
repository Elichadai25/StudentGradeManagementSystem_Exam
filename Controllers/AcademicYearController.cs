using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using StudentGradeManagementSystem.Data;
using StudentGradeManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;


namespace StudentGradeManagementSystem.Controllers
{
    [Authorize]
    public class AcademicYearController : Controller
    {
        private readonly DbConnectionFactory _dbFactory;

        public AcademicYearController(DbConnectionFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }
        // Display all academic years
        public async Task<IActionResult> Index()
        {
            List<AcademicYear> academicYears = new List<AcademicYear>();

            using var connection = _dbFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"SELECT AcademicYearID, YearName, StartDate, EndDate
                     FROM AcademicYears";

            using var command = new MySqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                academicYears.Add(new AcademicYear
                {
                    AcademicYearID = reader.GetInt32(reader.GetOrdinal("AcademicYearID")),
                    YearName = reader.GetString(reader.GetOrdinal("YearName")),
                    StartDate = reader.GetDateTime(reader.GetOrdinal("StartDate")),
                    EndDate = reader.GetDateTime(reader.GetOrdinal("EndDate"))
                });
            }

            return View(academicYears);
        }
        // Display the academic year registration form
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Save a new academic year
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AcademicYear academicYear)
        {
            if (academicYear.EndDate <= academicYear.StartDate)
            {
                ModelState.AddModelError(
                    "EndDate",
                    "End date must be after the start date.");
            }

            if (!ModelState.IsValid)
            {
                return View(academicYear);
            }

            try
            {
                using var connection = _dbFactory.CreateConnection();
                await connection.OpenAsync();

                string query = @"INSERT INTO AcademicYears
                         (YearName, StartDate, EndDate)
                         VALUES
                         (@YearName, @StartDate, @EndDate)";

                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@YearName", academicYear.YearName);
                command.Parameters.AddWithValue("@StartDate", academicYear.StartDate);
                command.Parameters.AddWithValue("@EndDate", academicYear.EndDate);

                await command.ExecuteNonQueryAsync();

                TempData["Success"] = "Academic year added successfully!";

                return RedirectToAction("Index");
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                ModelState.AddModelError(
                    "YearName",
                    "This academic year already exists.");

                return View(academicYear);
            }
        }
        // Display the academic year editing form
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            using var connection = _dbFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"SELECT AcademicYearID, YearName, StartDate, EndDate
                     FROM AcademicYears
                     WHERE AcademicYearID = @AcademicYearID";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@AcademicYearID", id);

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                AcademicYear academicYear = new AcademicYear
                {
                    AcademicYearID = reader.GetInt32(reader.GetOrdinal("AcademicYearID")),
                    YearName = reader.GetString(reader.GetOrdinal("YearName")),
                    StartDate = reader.GetDateTime(reader.GetOrdinal("StartDate")),
                    EndDate = reader.GetDateTime(reader.GetOrdinal("EndDate"))
                };

                return View(academicYear);
            }

            return NotFound();
        }

        // Save the updated academic year
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AcademicYear academicYear)
        {
            if (id != academicYear.AcademicYearID)
            {
                return BadRequest();
            }

            if (academicYear.EndDate <= academicYear.StartDate)
            {
                ModelState.AddModelError(
                    "EndDate",
                    "End date must be after the start date.");
            }

            if (!ModelState.IsValid)
            {
                return View(academicYear);
            }

            try
            {
                using var connection = _dbFactory.CreateConnection();
                await connection.OpenAsync();

                string query = @"UPDATE AcademicYears
                         SET YearName = @YearName,
                             StartDate = @StartDate,
                             EndDate = @EndDate
                         WHERE AcademicYearID = @AcademicYearID";

                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@YearName", academicYear.YearName);
                command.Parameters.AddWithValue("@StartDate", academicYear.StartDate);
                command.Parameters.AddWithValue("@EndDate", academicYear.EndDate);
                command.Parameters.AddWithValue("@AcademicYearID", academicYear.AcademicYearID);

                await command.ExecuteNonQueryAsync();

                TempData["Success"] = "Academic year updated successfully!";

                return RedirectToAction("Index");
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                ModelState.AddModelError(
                    "YearName",
                    "This academic year already exists.");

                return View(academicYear);
            }
        }

        // Display academic year deletion confirmation
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            using var connection = _dbFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"SELECT AcademicYearID, YearName, StartDate, EndDate
                     FROM AcademicYears
                     WHERE AcademicYearID = @AcademicYearID";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@AcademicYearID", id);

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                AcademicYear academicYear = new AcademicYear
                {
                    AcademicYearID = reader.GetInt32(reader.GetOrdinal("AcademicYearID")),
                    YearName = reader.GetString(reader.GetOrdinal("YearName")),
                    StartDate = reader.GetDateTime(reader.GetOrdinal("StartDate")),
                    EndDate = reader.GetDateTime(reader.GetOrdinal("EndDate"))
                };

                return View(academicYear);
            }

            return NotFound();
        }

        // Delete academic year
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                using var connection = _dbFactory.CreateConnection();
                await connection.OpenAsync();

                string query = "DELETE FROM AcademicYears WHERE AcademicYearID = @AcademicYearID";

                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@AcademicYearID", id);

                await command.ExecuteNonQueryAsync();

                TempData["Success"] = "Academic year deleted successfully!";
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                TempData["Error"] =
                    "This academic year cannot be deleted because it contains semesters.";
            }

            return RedirectToAction("Index");
        }
    }
}
