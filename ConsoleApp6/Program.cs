using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // -------------------------------
        // Step 1: Create Course Objects
        // -------------------------------
        Course course1 = new Course("CMSK154", "C# Fundamentals");
        Course course2 = new Course("CMSK152", "JavaScript Fundamentals");

        // ----------------------------------------
        // Step 2: Add Students to Course 1
        // ----------------------------------------
        course1.Students.Add(new Student(1, "John Jones"));
        course1.Students.Add(new Student(2, "Karen Knight"));
        course1.Students.Add(new Student(3, "Susan Stevens"));

        // ----------------------------------------
        // Step 3: Add Students to Course 2
        // ----------------------------------------
        course2.Students.Add(new Student(4, "Allan Anderson"));
        course2.Students.Add(new Student(5, "Gerry Garvis"));

        // ----------------------------------------
        // Step 4: Create List of Courses
        // ----------------------------------------
        List<Course> courses = new List<Course> { course1, course2 };

        // ----------------------------------------
        // Step 5: Display Output
        // ----------------------------------------
        Console.WriteLine("Course List");
        Console.WriteLine("------------------------------------------");

        int courseNumber = 1; // To number each course

        // Loop through each course
        foreach (Course course in courses)
        {
            // Display course details
            Console.WriteLine($"{courseNumber} {course.CourseCode}   {course.CourseName}");

            // Loop through students in the course
            foreach (Student student in course.Students)
            {
                // Display student details
                Console.WriteLine($"   {student.StudentId} {student.Name}");
            }

            courseNumber++; // Move to next course number
        }
    }
}