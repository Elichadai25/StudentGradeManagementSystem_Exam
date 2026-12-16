using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using StudentGradeManagementSystem.Data;
using StudentGradeManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
namespace StudentGradeManagementSystem.Controllers
{
    [Authorize]
    public class MarkController : Controller
    {
         
        private readonly DbConnectionFactory _dbFactory;

        public MarkController(DbConnectionFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }
        public async Task<IActionResult> Index()
        {
            List<Mark> marks = new List<Mark>();

            using var connection = _dbFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
        SELECT m.MarkID,
               m.CourseworkMark,
               m.ExamMark,
               (m.CourseworkMark + m.ExamMark) AS TotalMark,
               s.FirstName,
               s.LastName,
               s.RegistrationNumber,
               sub.SubjectName,
               sem.SemesterName,
               ay.YearName
        FROM Marks m
        INNER JOIN Students s
            ON m.StudentID = s.StudentID
        INNER JOIN Subjects sub
            ON m.SubjectID = sub.SubjectID
        INNER JOIN Semesters sem
            ON m.SemesterID = sem.SemesterID
        INNER JOIN AcademicYears ay
            ON sem.AcademicYearID = ay.AcademicYearID
        ORDER BY m.MarkID";

            using var command = new MySqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                marks.Add(new Mark
                {
                    MarkID = reader.GetInt32(reader.GetOrdinal("MarkID")),
                    CourseworkMark = reader.GetDecimal(reader.GetOrdinal("CourseworkMark")),
                    ExamMark = reader.GetDecimal(reader.GetOrdinal("ExamMark")),
                    StudentName =
                        reader.GetString(reader.GetOrdinal("FirstName")) + " " +
                        reader.GetString(reader.GetOrdinal("LastName")),
                    RegistrationNumber =
                        reader.GetString(reader.GetOrdinal("RegistrationNumber")),
                    SubjectName = reader.GetString(reader.GetOrdinal("SubjectName")),
                    SemesterName = reader.GetString(reader.GetOrdinal("SemesterName")),
                    YearName = reader.GetString(reader.GetOrdinal("YearName"))
                });
            }

            return View(marks);
        }

        // Display the mark registration form
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();
            return View();
        }

        // Save a new mark
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Mark mark)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdowns();
                return View(mark);
            }

            try
            {
                using var connection = _dbFactory.CreateConnection();
                await connection.OpenAsync();

                string query = @"INSERT INTO Marks
                         (StudentID, SubjectID, SemesterID,
                          CourseworkMark, ExamMark)
                         VALUES
                         (@StudentID, @SubjectID, @SemesterID,
                          @CourseworkMark, @ExamMark)";

                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@StudentID", mark.StudentID);
                command.Parameters.AddWithValue("@SubjectID", mark.SubjectID);
                command.Parameters.AddWithValue("@SemesterID", mark.SemesterID);
                command.Parameters.AddWithValue("@CourseworkMark", mark.CourseworkMark);
                command.Parameters.AddWithValue("@ExamMark", mark.ExamMark);

                await command.ExecuteNonQueryAsync();

                TempData["Success"] = "Student marks recorded successfully!";

                return RedirectToAction("Index");
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                ModelState.AddModelError("",
                    "Marks for this student, subject and semester already exist.");

                await LoadDropdowns();
                return View(mark);
            }
        }

        // Load students, subjects and semesters for dropdown lists
        private async Task LoadDropdowns()
        {
            List<Student> students = new List<Student>();
            List<Subject> subjects = new List<Subject>();
            List<Semester> semesters = new List<Semester>();

            using var connection = _dbFactory.CreateConnection();
            await connection.OpenAsync();

            // Load students
            string studentQuery = @"
        SELECT StudentID, FirstName, LastName, RegistrationNumber
        FROM Students
        ORDER BY FirstName";

            using (var command = new MySqlCommand(studentQuery, connection))
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    students.Add(new Student
                    {
                        StudentID = reader.GetInt32(reader.GetOrdinal("StudentID")),
                        FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                        LastName = reader.GetString(reader.GetOrdinal("LastName")),
                        RegistrationNumber = reader.GetString(reader.GetOrdinal("RegistrationNumber"))
                    });
                }
            }

            // Load subjects
            string subjectQuery = @"
        SELECT SubjectID, SubjectName
        FROM Subjects
        ORDER BY SubjectName";

            using (var command = new MySqlCommand(subjectQuery, connection))
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    subjects.Add(new Subject
                    {
                        SubjectID = reader.GetInt32(reader.GetOrdinal("SubjectID")),
                        SubjectName = reader.GetString(reader.GetOrdinal("SubjectName"))
                    });
                }
            }

            // Load semesters
            string semesterQuery = @"
        SELECT s.SemesterID, s.SemesterName, a.YearName
        FROM Semesters s
        INNER JOIN AcademicYears a
            ON s.AcademicYearID = a.AcademicYearID
        ORDER BY s.SemesterID";

            using (var command = new MySqlCommand(semesterQuery, connection))
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    semesters.Add(new Semester
                    {
                        SemesterID = reader.GetInt32(reader.GetOrdinal("SemesterID")),
                        SemesterName = reader.GetString(reader.GetOrdinal("SemesterName")),
                        YearName = reader.GetString(reader.GetOrdinal("YearName"))
                    });
                }
            }

            ViewBag.Students = students;
            ViewBag.Subjects = subjects;
            ViewBag.Semesters = semesters;
        }

        // Display the mark editing form
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            Mark? mark = null;

            using var connection = _dbFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
        SELECT MarkID, StudentID, SubjectID, SemesterID,
               CourseworkMark, ExamMark
        FROM Marks
        WHERE MarkID = @MarkID";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@MarkID", id);

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                mark = new Mark
                {
                    MarkID = reader.GetInt32(reader.GetOrdinal("MarkID")),
                    StudentID = reader.GetInt32(reader.GetOrdinal("StudentID")),
                    SubjectID = reader.GetInt32(reader.GetOrdinal("SubjectID")),
                    SemesterID = reader.GetInt32(reader.GetOrdinal("SemesterID")),
                    CourseworkMark = reader.GetDecimal(reader.GetOrdinal("CourseworkMark")),
                    ExamMark = reader.GetDecimal(reader.GetOrdinal("ExamMark"))
                };
            }

            if (mark == null)
            {
                return NotFound();
            }

            await LoadDropdowns();

            return View(mark);
        }

        // Save updated student marks
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Mark mark)
        {
            if (id != mark.MarkID)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                await LoadDropdowns();
                return View(mark);
            }

            try
            {
                using var connection = _dbFactory.CreateConnection();
                await connection.OpenAsync();

                string query = @"
            UPDATE Marks
            SET StudentID = @StudentID,
                SubjectID = @SubjectID,
                SemesterID = @SemesterID,
                CourseworkMark = @CourseworkMark,
                ExamMark = @ExamMark
            WHERE MarkID = @MarkID";

                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@StudentID", mark.StudentID);
                command.Parameters.AddWithValue("@SubjectID", mark.SubjectID);
                command.Parameters.AddWithValue("@SemesterID", mark.SemesterID);
                command.Parameters.AddWithValue("@CourseworkMark", mark.CourseworkMark);
                command.Parameters.AddWithValue("@ExamMark", mark.ExamMark);
                command.Parameters.AddWithValue("@MarkID", mark.MarkID);

                await command.ExecuteNonQueryAsync();

                TempData["Success"] = "Student marks updated successfully!";

                return RedirectToAction("Index");
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                ModelState.AddModelError("",
                    "Marks for this student, subject and semester already exist.");

                await LoadDropdowns();
                return View(mark);
            }
        }

        // Display the mark deletion confirmation page
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            Mark? mark = null;

            using var connection = _dbFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
        SELECT m.MarkID,
               m.CourseworkMark,
               m.ExamMark,
               s.FirstName,
               s.LastName,
               s.RegistrationNumber,
               sub.SubjectName,
               sem.SemesterName,
               ay.YearName
        FROM Marks m
        INNER JOIN Students s
            ON m.StudentID = s.StudentID
        INNER JOIN Subjects sub
            ON m.SubjectID = sub.SubjectID
        INNER JOIN Semesters sem
            ON m.SemesterID = sem.SemesterID
        INNER JOIN AcademicYears ay
            ON sem.AcademicYearID = ay.AcademicYearID
        WHERE m.MarkID = @MarkID";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@MarkID", id);

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                mark = new Mark
                {
                    MarkID = reader.GetInt32(reader.GetOrdinal("MarkID")),
                    CourseworkMark = reader.GetDecimal(reader.GetOrdinal("CourseworkMark")),
                    ExamMark = reader.GetDecimal(reader.GetOrdinal("ExamMark")),
                    StudentName =
                        reader.GetString(reader.GetOrdinal("FirstName")) + " " +
                        reader.GetString(reader.GetOrdinal("LastName")),
                    RegistrationNumber =
                        reader.GetString(reader.GetOrdinal("RegistrationNumber")),
                    SubjectName = reader.GetString(reader.GetOrdinal("SubjectName")),
                    SemesterName = reader.GetString(reader.GetOrdinal("SemesterName")),
                    YearName = reader.GetString(reader.GetOrdinal("YearName"))
                };
            }

            if (mark == null)
            {
                return NotFound();
            }

            return View(mark);
        }

        // Delete the selected student mark
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            using var connection = _dbFactory.CreateConnection();
            await connection.OpenAsync();

            string query = "DELETE FROM Marks WHERE MarkID = @MarkID";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@MarkID", id);

            await command.ExecuteNonQueryAsync();

            TempData["Success"] = "Student marks deleted successfully!";

            return RedirectToAction("Index");
        }
    }
}
