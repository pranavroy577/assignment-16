using System;
using System.Linq;
using System.Collections.Generic;

namespace LinqExamples
{
    class Program
    {
        static void Main(string[] args)
        {
            // Sample Data
            var students = new[]
            {
                new { Id = 1, Name = "Alice", Grade = 85, DeptId = 1 },
                new { Id = 2, Name = "Bob", Grade = 75, DeptId = 1 },
                new { Id = 3, Name = "Charlie", Grade = 85, DeptId = 2 },
                new { Id = 4, Name = "David", Grade = 95, DeptId = 2 },
                new { Id = 5, Name = "Eve", Grade = 60, DeptId = 3 }
            };

            var departments = new[]
            {
                new { Id = 1, Name = "HR" },
                new { Id = 2, Name = "IT" },
                new { Id = 3, Name = "Finance" }
            };

            // =====================================
            // 1️⃣ OrderBy & ThenBy
            // =====================================
            Console.WriteLine("=== ORDER BY & THEN BY ===");
            var orderedStudents = students
                .OrderBy(s => s.Grade)
                .ThenBy(s => s.Name);

            foreach (var s in orderedStudents)
                Console.WriteLine($"{s.Name} - Grade: {s.Grade}");
            Console.WriteLine();

            // =====================================
            // 2️⃣ GroupBy
            // =====================================
            Console.WriteLine("=== GROUP BY GRADE ===");
            var groupedByGrade = students.GroupBy(s => s.Grade);

            foreach (var group in groupedByGrade)
            {
                Console.WriteLine($"Grade: {group.Key}");
                foreach (var s in group)
                    Console.WriteLine($"  {s.Name}");
            }
            Console.WriteLine();

            // =====================================
            // 3️⃣ Join (Inner Join)
            // =====================================
            Console.WriteLine("=== INNER JOIN (Students + Departments) ===");
            var joinedData = students.Join(
                departments,
                s => s.DeptId,
                d => d.Id,
                (s, d) => new { s.Name, s.Grade, Department = d.Name }
            );

            foreach (var item in joinedData)
                Console.WriteLine($"{item.Name} ({item.Department}) - Grade: {item.Grade}");
            Console.WriteLine();

            // =====================================
            // 4️⃣ GroupJoin (Left Outer Join)
            // =====================================
            Console.WriteLine("=== GROUP JOIN (Departments with Students) ===");
            var groupJoinData = departments.GroupJoin(
                students,
                d => d.Id,
                s => s.DeptId,
                (d, stuGroup) => new
                {
                    Department = d.Name,
                    Students = stuGroup
                }
            );

            foreach (var dept in groupJoinData)
            {
                Console.WriteLine($"Department: {dept.Department}");
                foreach (var s in dept.Students)
                    Console.WriteLine($"  {s.Name}");
            }
            Console.WriteLine();

            // =====================================
            // 5️⃣ Aggregate
            // =====================================
            Console.WriteLine("=== AGGREGATE (Sum of Grades) ===");
            int totalGrades = students.Select(s => s.Grade).Aggregate((a, b) => a + b);
            double averageGrade = students.Average(s => s.Grade);

            Console.WriteLine($"Total Grades Sum: {totalGrades}");
            Console.WriteLine($"Average Grade: {averageGrade}");
            Console.WriteLine();

            // Combine all student names into one string
            Console.WriteLine("=== AGGREGATE (Combine Names) ===");
            string allNames = students.Select(s => s.Name)
                                      .Aggregate((a, b) => $"{a}, {b}");
            Console.WriteLine(allNames);
        }
    }
}
