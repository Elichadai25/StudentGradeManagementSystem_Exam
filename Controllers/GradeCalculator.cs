namespace StudentGradeManagementSystem.Controllers
{
    public class GradeCalculator
    {
        public static string GetGrade(decimal totalMark)
        {
            if (totalMark >= 80)
                return "A";

            if (totalMark >= 70)
                return "B";

            if (totalMark >= 60)
                return "C";

            if (totalMark >= 50)
                return "D";

            return "F";
        }

        public static string GetRemarks(decimal totalMark)
        {
            if (totalMark >= 80)
                return "Excellent";

            if (totalMark >= 70)
                return "Very Good";

            if (totalMark >= 60)
                return "Good";

            if (totalMark >= 50)
                return "Pass";

            return "Fail";
        }
    }
}
