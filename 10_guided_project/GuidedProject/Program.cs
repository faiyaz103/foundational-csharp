Student s1 = new Student("Sophia")
{
    examScores = new int[5] {90, 86, 87, 98, 100}
};

Student s2 = new Student("Andrew")
{
    examScores = new int[5] {92, 89, 81, 96, 90}
};

Student s3 = new Student("Emma")
{
    examScores = new int[5] {90, 85, 87, 98, 68}
};

Student s4 = new Student("Logan")
{
    examScores = new int[5] {90, 95, 87, 88, 96}
};

s1.Result();
s2.Result();
s3.Result();
s4.Result();

class Student
{
    public string studentName{get; set;}
    // Automatically creates an array of size 5 upon instantiation 
    public int[] examScores{get; set;} = new int[5];

    // Computed property using a switch expression
    public string studentGrade => GetAvgExamScore() switch
    {
        >= 97 => "A+",
        >= 93 => "A",
        >= 90 => "A-",
        >= 87 => "B+",
        >= 83 => "B",
        >= 80 => "B-",
        >= 77 => "C+",
        >= 73 => "C",
        >= 70 => "C-",
        >= 67 => "D+",
        >= 63 => "D",
        >= 60 => "D-",
        _     => "F"
    };

    public Student(string name)
    {
        studentName = name;
        Console.WriteLine($"Student: {studentName} added");
    }

    public decimal GetAvgExamScore()
    {
        return (decimal)examScores.Average();
    }

    public void Result()
    {   
        Console.WriteLine("------------");
        Console.WriteLine($"Student: {studentName}\nScores:");
        foreach(int score in examScores)
        {
            Console.WriteLine(score);
        }
        Console.WriteLine($"Avg Exam Score: {GetAvgExamScore()}");
        Console.WriteLine($"Grade: {studentGrade}");
    }
}