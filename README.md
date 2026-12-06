# 🎓 Class-Student — Part 2

<p align="center"><strong>A C# Student and Course Management project focused on object-oriented programming.</strong></p>

<p align="center">
<img src="https://img.shields.io/badge/C%23-Programming-239120?style=for-the-badge&logo=csharp&logoColor=white" />
<img src="https://img.shields.io/badge/Focus-OOP-6f42c1?style=for-the-badge" />
<img src="https://img.shields.io/badge/Collections-List%3CT%3E-0A7EA4?style=for-the-badge" />
</p>

## ✨ Features
- Store student name, ID, age, and major.
- Add multiple courses to a student.
- Validate course names and minimum course hours.
- Validate numeric input with `int.TryParse()`.
- Display student details and enrolled courses.

## 🧠 OOP concepts
Classes & Objects · Encapsulation · Fields & Properties · Constructors · Copy Constructor · Access Modifiers · Object Composition · Generic Collections (`List<T>`) · Input Validation.

## 🧩 Class relationship
```mermaid
classDiagram
 class Student {
  +string Name
  +int Age
  +int Id
  +string Major
  +List~Course~ Courses
  +AddCourse()
  +Print()
 }
 class Course {
  +string Name
  +int Hours
 }
 Student "1" --> "0..*" Course : contains
```

## ▶️ Run
Open the project in Visual Studio and run the console application, or use `dotnet run` from its project directory.

## 👨‍💻 Author
**Abdullah Mandour** · [GitHub](https://github.com/AbdullahMandour)
