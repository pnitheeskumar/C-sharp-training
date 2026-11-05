
using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Department { get; set; } = "";
    public int Marks { get; set; }
}

class Program
{
    static void Main()
    {
        List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "Arun", Department = "CSE", Marks = 85 },
            new Student { Id = 2, Name = "Priya", Department = "IT", Marks = 90 },
            new Student { Id = 3, Name = "Kumar", Department = "CSE", Marks = 45 },
            new Student { Id = 4, Name = "Divya", Department = "ECE", Marks = 75 },
            new Student { Id = 5, Name = "Ravi", Department = "IT", Marks = 35 }
        };

        // 1. WHERE - Marks below 30
        Console.WriteLine("\nMarks Below 30");

        var result1 = students.Where(s => s.Marks < 30);

        foreach (var s in result1)
        {
            Console.WriteLine(s.Name + " - " + s.Marks);
        }

        // 2. WHERE - Marks above 80
        Console.WriteLine("\nMarks Above 80");

        var result2 = students.Where(s => s.Marks > 80);

        foreach (var s in result2)
        {
            Console.WriteLine(s.Name + " - " + s.Marks);
        }

        // 3. SELECT - Student Names
        Console.WriteLine("\nStudent Names");

        var result3 = students.Select(s => s.Name);

        foreach (var name in result3)
        {
            Console.WriteLine(name);
        }

        // 4. GROUPBY - Department
        Console.WriteLine("\nGroup By Department");

        var result4 = students.GroupBy(s => s.Department);

        foreach (var group in result4)
        {
            Console.WriteLine("Department: " + group.Key);

            foreach (var student in group)
            {
                Console.WriteLine(student.Name + " - " + student.Marks);
            }
        }

        // 5. WHERE + GROUPBY - Marks above 90
        Console.WriteLine("\nStudents Above 90 Grouped By Department");

        var result5 = students.Where(s => s.Marks > 90)
                              .GroupBy(s => s.Department);

        foreach (var group in result5)
        {
            Console.WriteLine("Department: " + group.Key);

            foreach (var student in group)
            {
                Console.WriteLine(student.Name + " - " + student.Marks);
            }
        }

        // 6. MAX
        Console.WriteLine("\nMAX");

        int result6 = students.Max(s => s.Marks);

        Console.WriteLine("Highest Marks: " + result6);

        // 7. MIN
        Console.WriteLine("\nMIN");

        int result7 = students.Min(s => s.Marks);

        Console.WriteLine("Lowest Marks: " + result7);

        // 8. GROUPBY + MAX
        Console.WriteLine("\nMaximum Marks By Department");

        var result8 = students.GroupBy(s => s.Department);

        foreach (var group in result8)
        {
            Console.WriteLine("Department: " + group.Key);
            Console.WriteLine("Maximum Mark: " + group.Max(s => s.Marks));
        }

        // 9. GROUPBY + MIN + COUNT
        Console.WriteLine("\nMinimum Marks and Student Count By Department");

        var result9 = students.GroupBy(s => s.Department);

        foreach (var group in result9)
        {
            Console.WriteLine("Department: " + group.Key);
            Console.WriteLine("Minimum Mark: " + group.Min(s => s.Marks));
            Console.WriteLine("Count of Students: " + group.Count());
        }
    }
}
