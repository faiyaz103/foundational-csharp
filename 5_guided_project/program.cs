using System;
using System.Collections.Generic;

Student s1 = new Student("Sophia");

s1.courses.Add(new Course("English 101", 4, 3));
s1.courses.Add(new Course("Algebra 101", 3, 3));
s1.courses.Add(new Course("Biology 101", 3, 4));
s1.courses.Add(new Course("Computer Science I", 3, 4));
s1.courses.Add(new Course("Psychology 101", 4, 3));

int totalCredHrs=0, totalGradePts=0;
foreach(Course course in s1.courses)
{
    totalCredHrs+=course.creditHrs;
    totalGradePts+=course.grade*course.creditHrs;
}

Console.WriteLine($"Total Credit Hours: {totalCredHrs}\nTotal Grade Points: {totalGradePts}");

s1.gpa = (decimal)totalGradePts/totalCredHrs;

Console.WriteLine($"GPA of student {s1.studentName} is {s1.gpa:F2}");

class Course
{
    public string courseName {get; set;}
    public int grade {get; set;}
    public int creditHrs {get; set;}

    public Course(string name, int grd, int hrs)
    {
        courseName=name;
        grade=grd;
        creditHrs=hrs;
        Console.WriteLine($"Successfully added course: {courseName}, credit: {creditHrs}, grade: {grade}");
    }
}

class Student
{
    public string studentName {get; set;}
    public decimal gpa {get; set;}
    public List<Course> courses {get; set;} = new List<Course>();

    public Student(string name)
    {
        studentName = name;
        Console.WriteLine($"Successfully added student: {studentName}");
    }
}

