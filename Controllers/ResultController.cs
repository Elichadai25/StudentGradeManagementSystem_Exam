using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using StudentGradeManagementSystem.Data;
using StudentGradeManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;

namespace StudentGradeManagementSystem.Controllers
{
    [Authorize]
    public class ResultController : Controller
    {
        private readonly DbConnectionFactory _dbFactory;

        public ResultController(DbConnectionFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }
        public async Task<IActionResult> Index()
        {
            List<StudentResult> results = new List<StudentResult>();

            using var connection = _dbFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
        SELECT s.StudentID,
               s.RegistrationNumber,
               s.FirstName,
               s.LastName,
               sub.SubjectName,
               sem.SemesterName,
               ay.YearName,
               m.CourseworkMark,
               m.ExamMark,
               (m.CourseworkMark + m.ExamMark) AS TotalMark
        FROM Marks m
        INNER JOIN Students s
            ON m.StudentID = s.StudentID
        INNER JOIN Subjects sub
            ON m.SubjectID = sub.SubjectID
        INNER JOIN Semesters sem
            ON m.SemesterID = sem.SemesterID
        INNER JOIN AcademicYears ay
            ON sem.AcademicYearID = ay.AcademicYearID
        ORDER BY s.FirstName, sub.SubjectName";

            using var command = new MySqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                decimal totalMark =
                    reader.GetDecimal(reader.GetOrdinal("TotalMark"));

                results.Add(new StudentResult
                {
                    StudentID = reader.GetInt32(reader.GetOrdinal("StudentID")),

                    RegistrationNumber =
                        reader.GetString(reader.GetOrdinal("RegistrationNumber")),

                    StudentName =
                        reader.GetString(reader.GetOrdinal("FirstName")) + " " +
                        reader.GetString(reader.GetOrdinal("LastName")),

                    SubjectName =
                        reader.GetString(reader.GetOrdinal("SubjectName")),

                    SemesterName =
                        reader.GetString(reader.GetOrdinal("SemesterName")),

                    YearName =
                        reader.GetString(reader.GetOrdinal("YearName")),

                    CourseworkMark =
                        reader.GetDecimal(reader.GetOrdinal("CourseworkMark")),

                    ExamMark =
                        reader.GetDecimal(reader.GetOrdinal("ExamMark")),

                    TotalMark = totalMark,

                    Grade = GradeCalculator.GetGrade(totalMark),

                    Remarks = GradeCalculator.GetRemarks(totalMark)
                });
            }

            return View(results);
        }
    }
}
    