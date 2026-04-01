using System.Collections.Generic; // Needed for List

// This class represents a course
public class Course
{
    // Property to store course code
    public string CourseCode { get; set; }

    // Property to store course name
    public string CourseName { get; set; }

    // List to store students enrolled in the course
    public List<Student> Students { get; set; }

    // Constructor to initialize course object
    public Course(string courseCode, string courseName)
    {
        CourseCode = courseCode;   // Assign course code
        CourseName = courseName;   // Assign course name

        // Initialize empty student list
        Students = new List<Student>();
    }
}