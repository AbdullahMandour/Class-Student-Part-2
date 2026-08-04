// See https://aka.ms/new-console-template for more information

Main();
void Main()
{
    PrintMsg("Welcome To Student Project");

    //made object od class
    Student student = new Student();

    //=========================
    // Student Information
    //=========================

    Console.WriteLine("Please Enter Your name");
    student.Name = Console.ReadLine();

    Console.WriteLine("Please Enter Your Major");
    student.Major = Console.ReadLine();

    ReadNumber("Your ID", out int id);
        student.Id = id;

    ReadNumber("Your Age", out int age);
    student.Age = age;


    //==========================
    //Course
    //==========================


    int count = 1;
    char userInput = 'A';
    while (userInput != 'C')
    {
        Console.WriteLine($"\n========== Course {count++} ===========");


        //Read Course Name
        string CourseName = ReadCouseName();

        // Read Course Hours

        int CourseHours = ReadCoursesHours();

        //creat object
        Course course = new Course(CourseName, CourseHours);

        //Add course
        student.AddCourse(course);
        Console.WriteLine("\nCourse Added Successfully!");


        Console.WriteLine("\nFor Exit Press C");
        Console.WriteLine("For Continue Press Any Other Key");

        userInput = Convert.ToChar(Console.ReadLine().ToUpper());

    }
    //====================
    //Print Student
    //====================
    student.Print();

    //====================
    //Print Course
    //====================
    student.PrintCoursec();
}

void PrintMsg(string msg)
{
    Console.WriteLine("******************************");
    Console.WriteLine(msg);
    Console.WriteLine("******************************");
}
 
// Valedation
bool ReadNumber(string fName,out int number)
{
    Console.WriteLine($"Please Enter {fName}");
    while (!int.TryParse(Console.ReadLine(), out number)) 
    {
        Console.WriteLine($"Invalid {fName}. Please Enter Again");
    }
    return true;
}


//************************
int ReadCoursesHours()
{
    int hours;
    do
    {
        Console.WriteLine("Please Enter Courses Hours");

        if (!int.TryParse(Console.ReadLine(), out hours))
        {
            Console.WriteLine("Invalid Hours! Please Enter A Number.");
            hours = 0;
        }
        if (hours < 2)
        {
            Console.WriteLine("Course Hours Must Be At Least 2.");

        }
    } while (hours < 2);
    return hours;
}


// Read Course Name
string ReadCouseName()
{
    string courseName;
    do
    {
        Console.WriteLine("Please Enter Course Name");
        courseName = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(courseName))
        {
            Console.WriteLine("Course Name Cannot Be Empty!");

        }
    } while (string.IsNullOrWhiteSpace(courseName));
    return courseName;
}
//************************



class Student

{
    //*********************
    string _Name;
    int _Age;
    //*********************


    public string Name {
        get
        {
            return _Name;
        }              
        set
        {
            if(value.Length<=150)
                _Name = value;
         else
            {
            Console.WriteLine("Please Enter Name Length <= 150");
             }
        }  
    }
    public int Age
    {
        get
        {
            return _Age;
        }
        set
        {
            if(value>20)
                _Age = value;
        }
    }
    public int Id { get; set; }
    
    public string Major {  get; set; }

    // List of Course
    public List<Course> ocourse { get; }


    //defult Constractor
    public Student()
    {
        Id = 0;
        Age = 0;

        // Initialize List
        ocourse = new List<Course>();
    }
    // Parameterized Constructor
    public Student(string name, int age, string major)
    {
        Name = name;
        Age = age;
        Major = major;
        ocourse= new List<Course>();

    }

    //Copy Constractor
    public Student (Student oCopyStudent)
    {
        Id= oCopyStudent.Id;
        Age = oCopyStudent.Age;
        Major = oCopyStudent.Major;
        Name= oCopyStudent.Name;

        ocourse = new List<Course>(oCopyStudent.ocourse);
    }

   public void Print()
    {
        Console.WriteLine($@"\nStudent Name : {Name}
        Student ID : {Id}
        Student Age : {Age}
        Student Major : {Major}");
    }


   public void AddCourse(Course cousre)
    {
        ocourse.Add(cousre);
    }

    // Print Coursec
    public void PrintCoursec()
    {
        Console.WriteLine("********* Student Courses *********");
        foreach(Course course in ocourse)
        {
            Console.WriteLine(
               $"Course Name: {course.Name} | Hours: {course.Hours}"
           );
        }
    }
}





// course class

class Course
{ 
    public string Name { get;private set; }
    public int Hours {  get; private set; }

    // Parameterized Constructor
    // Course cannot be created without Name and Hours

    public Course(string name,int hours)
    {
        Name=name;
        Hours=hours;
    }

}


