using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using StudentGradeManagementSystem.Data;
using StudentGradeManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
namespace StudentGradeManagementSystem.Controllers
{
    [Authorize]
    public class SemesterController : Controller
    {
         
        private readonly DbConnectionFactory _dbFactory;

        public SemesterController(DbConnectionFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        // Display all semesters
        public async Task<IActionResult> Index()
        {
            List<Semester> semesters = new List<Semester>();

            using var connection = _dbFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
        SELECT s.SemesterID, s.SemesterName, s.AcademicYearID,
               s.StartDate, s.EndDate, a.YearName
        FROM Semesters s
        INNER JOIN AcademicYears a
            ON s.AcademicYearID = a.AcademicYearID";

            using var command = new MySqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                semesters.Add(new Semester
                {
                    SemesterID = reader.GetInt32(reader.GetOrdinal("SemesterID")),
                    SemesterName = reader.GetString(reader.GetOrdinal("SemesterName")),
                    AcademicYearID = reader.GetInt32(reader.GetOrdinal("AcademicYearID")),
                    StartDate = reader.GetDateTime(reader.GetOrdinal("StartDate")),
                    EndDate = reader.GetDateTime(reader.GetOrdinal("EndDate")),
                    YearName = reader.GetString(reader.GetOrdinal("YearName"))
                });
            }

            return View(semesters);
        }
        // Display the semester registration form
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadAcademicYears();
            return View();
        }

        // Save a new semester
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Semester semester)
        {
            if (semester.EndDate <= semester.StartDate)
            {
                ModelState.AddModelError(
                    "EndDate",
                    "End date must be after the start date.");
            }
            using var connection = _dbFactory.CreateConnection();
            await connection.OpenAsync();

            string dateQuery = @"
    SELECT StartDate, EndDate
    FROM AcademicYears
    WHERE AcademicYearID = @AcademicYearID";

            using var dateCommand = new MySqlCommand(dateQuery, connection);
            dateCommand.Parameters.AddWithValue("@AcademicYearID", semester.AcademicYearID);

            using var dateReader = await dateCommand.ExecuteReaderAsync();

            if (await dateReader.ReadAsync())
            {
                DateTime academicYearStart = dateReader.GetDateTime(0);
                DateTime academicYearEnd = dateReader.GetDateTime(1);

                if (semester.StartDate < academicYearStart ||
                    semester.EndDate > academicYearEnd)
                {
                    ModelState.AddModelError(
                        "StartDate",
                        "Semester dates must fall within the selected academic year.");
                }
            }
            else
            {
                ModelState.AddModelError(
                    "AcademicYearID",
                    "Please select a valid academic year.");
            }

            await dateReader.CloseAsync();

            if (!ModelState.IsValid)
            {
                await LoadAcademicYears();
                return View(semester);
            }
           
            try
            {
      
                string query = @"INSERT INTO Semesters
                         (SemesterName, AcademicYearID, StartDate, EndDate)
                         VALUES
                         (@SemesterName, @AcademicYearID, @StartDate, @EndDate)";

                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@SemesterName", semester.SemesterName);
                command.Parameters.AddWithValue("@AcademicYearID", semester.AcademicYearID);
                command.Parameters.AddWithValue("@StartDate", semester.StartDate);
                command.Parameters.AddWithValue("@EndDate", semester.EndDate);

                await command.ExecuteNonQueryAsync();

                TempData["Success"] = "Semester added successfully!";

                return RedirectToAction("Index");
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                ModelState.AddModelError(
                    "SemesterName",
                    "This semester name already exists for the selected academic year.");

                await LoadAcademicYears();
                return View(semester);
            }
        }

        // Load academic years for the dropdown list
        private async Task LoadAcademicYears()
        {
            List<AcademicYear> academicYears = new List<AcademicYear>();

            using var connection = _dbFactory.CreateConnection();
            await connection.OpenAsync();

            string query = "SELECT AcademicYearID, YearName FROM AcademicYears";

            using var command = new MySqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                academicYears.Add(new AcademicYear
                {
                    AcademicYearID = reader.GetInt32(reader.GetOrdinal("AcademicYearID")),
                    YearName = reader.GetString(reader.GetOrdinal("YearName"))
                });
            }

            ViewBag.AcademicYears = academicYears;
        }

        // Display the semester editing form
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            Semester? semester = null;

            using var connection = _dbFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"SELECT SemesterID, SemesterName, AcademicYearID,
                            StartDate, EndDate
                     FROM Semesters
                     WHERE SemesterID = @SemesterID";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@SemesterID", id);

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                semester = new Semester
                {
                    SemesterID = reader.GetInt32(reader.GetOrdinal("SemesterID")),
                    SemesterName = reader.GetString(reader.GetOrdinal("SemesterName")),
                    AcademicYearID = reader.GetInt32(reader.GetOrdinal("AcademicYearID")),
                    StartDate = reader.GetDateTime(reader.GetOrdinal("StartDate")),
                    EndDate = reader.GetDateTime(reader.GetOrdinal("EndDate"))
                };
            }

            if (semester == null)
            {
                return NotFound();
            }

            await LoadAcademicYears();

            return View(semester);
        }

        // Save the updated semester
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Semester semester)
        {
            if (id != semester.SemesterID)
            {
                return BadRequest();
            }

            if (semester.EndDate <= semester.StartDate)
            {
                ModelState.AddModelError(
                    "EndDate",
                    "End date must be after the start date.");
            }
            using var connection = _dbFactory.CreateConnection();
            await connection.OpenAsync();

            string dateQuery = @"
    SELECT StartDate, EndDate
    FROM AcademicYears
    WHERE AcademicYearID = @AcademicYearID";

            using var dateCommand = new MySqlCommand(dateQuery, connection);
            dateCommand.Parameters.AddWithValue("@AcademicYearID", semester.AcademicYearID);

            using var dateReader = await dateCommand.ExecuteReaderAsync();

            if (await dateReader.ReadAsync())
            {
                DateTime academicYearStart = dateReader.GetDateTime(0);
                DateTime academicYearEnd = dateReader.GetDateTime(1);

                if (semester.StartDate < academicYearStart ||
                    semester.EndDate > academicYearEnd)
                {
                    ModelState.AddModelError(
                        "StartDate",
                        "Semester dates must fall within the selected academic year.");
                }
            }
            else
            {
                ModelState.AddModelError(
                    "AcademicYearID",
                    "Please select a valid academic year.");
            }

            await dateReader.CloseAsync();
            if (!ModelState.IsValid)
            {
                await LoadAcademicYears();
                return View(semester);
            }

            try
            {
                string query = @"UPDATE Semesters
                         SET SemesterName = @SemesterName,
                             AcademicYearID = @AcademicYearID,
                             StartDate = @StartDate,
                             EndDate = @EndDate
                         WHERE SemesterID = @SemesterID";

                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@SemesterName", semester.SemesterName);
                command.Parameters.AddWithValue("@AcademicYearID", semester.AcademicYearID);
                command.Parameters.AddWithValue("@StartDate", semester.StartDate);
                command.Parameters.AddWithValue("@EndDate", semester.EndDate);
                command.Parameters.AddWithValue("@SemesterID", semester.SemesterID);

                await command.ExecuteNonQueryAsync();

                TempData["Success"] = "Semester updated successfully!";

                return RedirectToAction("Index");
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                ModelState.AddModelError(
                    "SemesterName",
                    "This semester already exists for the selected academic year.");

                await LoadAcademicYears();
                return View(semester);
            }
        }
        // Display the semester deletion confirmation page
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            Semester? semester = null;

            using var connection = _dbFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"SELECT s.SemesterID, s.SemesterName,
                            s.StartDate, s.EndDate, a.YearName
                     FROM Semesters s
                     INNER JOIN AcademicYears a
                         ON s.AcademicYearID = a.AcademicYearID
                     WHERE s.SemesterID = @SemesterID";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@SemesterID", id);

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                semester = new Semester
                {
                    SemesterID = reader.GetInt32(reader.GetOrdinal("SemesterID")),
                    SemesterName = reader.GetString(reader.GetOrdinal("SemesterName")),
                    StartDate = reader.GetDateTime(reader.GetOrdinal("StartDate")),
                    EndDate = reader.GetDateTime(reader.GetOrdinal("EndDate")),
                    YearName = reader.GetString(reader.GetOrdinal("YearName"))
                };
            }

            if (semester == null)
            {
                return NotFound();
            }

            return View(semester);
        }

        // Delete the semester
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                using var connection = _dbFactory.CreateConnection();
                await connection.OpenAsync();

                string query = "DELETE FROM Semesters WHERE SemesterID = @SemesterID";

                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@SemesterID", id);

                await command.ExecuteNonQueryAsync();

                TempData["Success"] = "Semester deleted successfully!";
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                TempData["Error"] =
                    "This semester cannot be deleted because marks have been recorded for it.";
            }

            return RedirectToAction("Index");
        }
    }
}
