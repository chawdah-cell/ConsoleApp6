// This class represents a student
public class Student
{
    // Property to store student ID
    public int StudentId { get; set; }

    // Property to store student name
    public string Name { get; set; }

    // Constructor to initialize student object
    public Student(int studentId, string name)
    {
        StudentId = studentId; // Assign ID
        Name = name;           // Assign Name
    }
}