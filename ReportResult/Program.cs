using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
namespace ReportResult
{   

    public class TeacherCourseRow
    {
        public string TeacherName { get; set; }
        public string Address { get; set; }
        public string CourseName { get; set; }
    }

    public class TeacherView
    {
        public string TeacherName { get; set; }
        public string Address { get; set; }
        public List<string> Courses { get; set; } = new List<string>();
    }

    internal class Program
    {
        static void Main()
        {
             List<TeacherCourseRow> rows = new List<TeacherCourseRow>
            {
                new TeacherCourseRow { TeacherName = "James Peterson", Address = "44 March Way, Glebe 56100", CourseName = "Economics" },
                new TeacherCourseRow { TeacherName = "James Peterson", Address = "44 March Way, Glebe 56100", CourseName = "Dentistry" },
                new TeacherCourseRow { TeacherName = "Sarah Francis", Address = null, CourseName = "Computer Science" },
                new TeacherCourseRow { TeacherName = "Shane Cobson", Address = "105 Mist Road, Faulkner 56410", CourseName = "Medicine" },
                new TeacherCourseRow { TeacherName = "Tom Hardy", Address = "1 Lonely St, Nowhere 00000", CourseName = null }
            };

            var teachers = rows
                .GroupBy(x => new { x.TeacherName, x.Address })
                .Select(g => new TeacherView
                {
                    TeacherName = g.Key.TeacherName,
                    Address = g.Key.Address,
                    Courses = g
                        .Where(x => !string.IsNullOrWhiteSpace(x.CourseName))
                        .Select(x => x.CourseName)
                        .Distinct()
                        .ToList()
                })
                .ToList();

            foreach (var teacher in teachers)
            {
                Console.WriteLine($"Teacher : {teacher.TeacherName}");
                Console.WriteLine($"Address : {teacher.Address ?? "NULL"}");

                if (teacher.Courses.Any())
                {
                    Console.WriteLine("Courses :");
                    foreach (var course in teacher.Courses)
                    {
                        Console.WriteLine($"   - {course}");
                    }
                }
                else
                {
                    Console.WriteLine("Courses : NULL");
                }

                Console.WriteLine(new string('-', 40));
            }
        }
    }
}
