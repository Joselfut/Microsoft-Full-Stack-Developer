using System;
using System.Collections.Generic;
using System.Linq;

// This class represents a student and stores their personal information and grades.
public class Student
{
    public int StudentId { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<double> Grades { get; set; } = new List<double>();
}

// This class contains the application logic for the grade management system.
public class Program
{
    // A list that stores all students registered in the system.
    private static List<Student> students = new List<Student>();

    // Main entry point of the application.
    public static void Main(string[] args)
    {
        bool isRunning = true;

        // The application keeps running until the user chooses to exit.
        while (isRunning)
        {
            // Display the main menu to the user.
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("Student Grade Management System");
            Console.WriteLine("========================================");
            Console.WriteLine("1. Add a student");
            Console.WriteLine("2. Add a grade");
            Console.WriteLine("3. View all students");
            Console.WriteLine("4. View student report");
            Console.WriteLine("5. Exit");
            Console.WriteLine("========================================");
            Console.Write("Choose an option: ");

            string? choice = Console.ReadLine();

            // Validate whether the user entered a value.
            if (string.IsNullOrWhiteSpace(choice))
            {
                Console.WriteLine("Please enter a valid menu option.");
                Pause();
                continue;
            }

            // Use a switch statement to respond to the selected menu option.
            switch (choice.Trim())
            {
                case "1":
                    AddStudent();
                    break;
                case "2":
                    AddGrade();
                    break;
                case "3":
                    DisplayStudents();
                    break;
                case "4":
                    DisplayStudentReport();
                    break;
                case "5":
                    isRunning = false;
                    Console.WriteLine("Thank you for using the Student Grade Management System.");
                    break;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    Pause();
                    break;
            }
        }
    }

    // Adds a new student to the system.
    public static void AddStudent()
    {
        Console.Write("Enter student name: ");
        string? name = Console.ReadLine();

        // Check that the student name is not empty.
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Student name cannot be empty.");
            Pause();
            return;
        }

        int newId = GetNextStudentId();
        Student student = new Student
        {
            StudentId = newId,
            Name = name.Trim()
        };

        students.Add(student);
        Console.WriteLine($"Student '{student.Name}' was added successfully with ID {student.StudentId}.");
        Pause();
    }

    // Adds a grade to an existing student.
    public static void AddGrade()
    {
        if (students.Count == 0)
        {
            Console.WriteLine("There are no students in the system yet.");
            Pause();
            return;
        }

        DisplayStudents();
        Console.Write("Enter the student ID to add a grade: ");
        string? input = Console.ReadLine();

        // Ensure the ID entered is valid.
        if (!int.TryParse(input, out int studentId))
        {
            Console.WriteLine("Invalid student ID.");
            Pause();
            return;
        }

        Student? student = students.FirstOrDefault(s => s.StudentId == studentId);

        if (student == null)
        {
            Console.WriteLine("Student not found.");
            Pause();
            return;
        }

        Console.Write($"Enter grade for {student.Name}: ");
        string? gradeInput = Console.ReadLine();

        // Validate the grade is within the accepted range.
        if (!double.TryParse(gradeInput, out double grade) || grade < 0 || grade > 100)
        {
            Console.WriteLine("Grade must be a number between 0 and 100.");
            Pause();
            return;
        }

        student.Grades.Add(grade);
        Console.WriteLine($"Grade {grade} added for {student.Name}.");
        Pause();
    }

    // Shows all registered students.
    public static void DisplayStudents()
    {
        Console.WriteLine("\nStudent List");

        if (students.Count == 0)
        {
            Console.WriteLine("No students available.");
            Pause();
            return;
        }

        foreach (Student student in students)
        {
            Console.WriteLine($"ID: {student.StudentId} | Name: {student.Name}");
        }

        Pause();
    }

    // Displays the detailed academic report for one student.
    public static void DisplayStudentReport()
    {
        if (students.Count == 0)
        {
            Console.WriteLine("There are no students to report.");
            Pause();
            return;
        }

        DisplayStudents();
        Console.Write("Enter the student ID to view the report: ");
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int studentId))
        {
            Console.WriteLine("Invalid student ID.");
            Pause();
            return;
        }

        Student? student = students.FirstOrDefault(s => s.StudentId == studentId);

        if (student == null)
        {
            Console.WriteLine("Student not found.");
            Pause();
            return;
        }

        Console.WriteLine($"\nReport for {student.Name} (ID: {student.StudentId})");

        if (student.Grades.Count == 0)
        {
            Console.WriteLine("No grades recorded yet.");
            Pause();
            return;
        }

        double total = 0;
        double highest = student.Grades[0];
        double lowest = student.Grades[0];

        // This loop checks all grades to calculate summary values.
        for (int i = 0; i < student.Grades.Count; i++)
        {
            total += student.Grades[i];

            if (student.Grades[i] > highest)
            {
                highest = student.Grades[i];
            }

            if (student.Grades[i] < lowest)
            {
                lowest = student.Grades[i];
            }
        }

        double average = CalculateAverage(student.Grades);
        string letterGrade = GetLetterGrade(average);

        Console.WriteLine("Grades:");
        for (int i = 0; i < student.Grades.Count; i++)
        {
            Console.WriteLine($"  Grade {i + 1}: {student.Grades[i]}");
        }

        Console.WriteLine($"Average: {average:F2}");
        Console.WriteLine($"Highest: {highest}");
        Console.WriteLine($"Lowest: {lowest}");
        Console.WriteLine($"Letter Grade: {letterGrade}");

        // Determine the student's performance level based on the average grade.
        if (average >= 90)
        {
            Console.WriteLine("Performance: Excellent");
        }
        else if (average >= 75)
        {
            Console.WriteLine("Performance: Good");
        }
        else if (average >= 60)
        {
            Console.WriteLine("Performance: Satisfactory");
        }
        else
        {
            Console.WriteLine("Performance: Needs Improvement");
        }

        Pause();
    }

    // Calculates the average of a list of grades.
    public static double CalculateAverage(List<double> grades)
    {
        if (grades.Count == 0)
        {
            return 0;
        }

        double total = 0;
        for (int i = 0; i < grades.Count; i++)
        {
            total += grades[i];
        }

        return total / grades.Count;
    }

    // Converts the numeric average into a letter grade.
    public static string GetLetterGrade(double average)
    {
        if (average >= 90)
        {
            return "A";
        }
        else if (average >= 80)
        {
            return "B";
        }
        else if (average >= 70)
        {
            return "C";
        }
        else if (average >= 60)
        {
            return "D";
        }
        else
        {
            return "F";
        }
    }

    // Generates the next unique ID for the next student.
    public static int GetNextStudentId()
    {
        if (students.Count == 0)
        {
            return 1001;
        }

        return students.Max(student => student.StudentId) + 1;
    }

    // Pauses execution until the user presses Enter.
    public static void Pause()
    {
        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadLine();
    }
}
