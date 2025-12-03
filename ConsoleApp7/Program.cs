using System;
using System.Collections.Generic;
using System.Linq;


public class Student
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string GroupName { get; set; }
    public double AverageScore { get; set; }  
}

class Program
{
    static void Main(string[] args)
    {
        
        List<Student> students = new List<Student>
        {
            new Student { Name = "Alice", Age = 20, GroupName = "Group A", AverageScore = 4.5 },
            new Student { Name = "Bob", Age = 21, GroupName = "Group A", AverageScore = 3.8 },
            new Student { Name = "Charlie", Age = 19, GroupName = "Group A", AverageScore = 4.2 },
            new Student { Name = "David", Age = 22, GroupName = "Group B", AverageScore = 4.7 },
            new Student { Name = "Eve", Age = 20, GroupName = "Group B", AverageScore = 3.9 },
            new Student { Name = "Frank", Age = 23, GroupName = "Group C", AverageScore = 4.1 },
            new Student { Name = "Grace", Age = 21, GroupName = "Group C", AverageScore = 4.8 },
            new Student { Name = "Henry", Age = 19, GroupName = "Group C", AverageScore = 3.5 }
        };

       
        var groupStatistics = from student in students
                              group student by student.GroupName into studentGroup
                              select new
                              {
                                  GroupName = studentGroup.Key,
                                  StudentCount = studentGroup.Count(),
                                  AverageAge = studentGroup.Average(s => s.Age),
                                  MaxAverageScore = studentGroup.Max(s => s.AverageScore)
                              };

        Console.WriteLine("Детальный отчет по группам студентов:");
        Console.WriteLine("-------------------------------------");

        foreach (var group in groupStatistics)
        {
            Console.WriteLine($"Название группы: {group.GroupName}");
            Console.WriteLine($"Количество студентов: {group.StudentCount}");
            Console.WriteLine($"Средний возраст: {group.AverageAge:F2}");  
            Console.WriteLine($"Максимальный средний балл: {group.MaxAverageScore:F2}");
            Console.WriteLine("-------------------------------------");
        }

        Console.WriteLine("Отчет завершен.");
    }
}