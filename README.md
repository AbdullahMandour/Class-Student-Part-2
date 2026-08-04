# Class-Student-Part-2
# 🎓 Student Management System – Part 2

A **C# Console Application** designed to practice and demonstrate **Object-Oriented Programming (OOP)** concepts through a simple Student and Course Management System.

## 🚀 Features

* 👨‍🎓 Create and manage student information.
* 📝 Enter Student Name, ID, Age, and Major.
* 📚 Add multiple courses to a student.
* ⏱️ Validate course hours to ensure they are at least 2 hours.
* ✏️ Validate course names to prevent empty input.
* 🔢 Validate numeric inputs using `int.TryParse()`.
* 📋 Display student information and registered courses.

## 🧠 OOP Concepts Applied

* **Classes & Objects**
* **Encapsulation**
* **Properties & Fields**
* **Constructors**
* **Parameterized Constructor**
* **Default Constructor**
* **Copy Constructor**
* **Access Modifiers**
* **Object Composition**
* **Generic Collections – `List<T>`**
* **Methods**
* **Input Validation**

## 🛠️ Technologies

* **C#**
* **.NET**
* **Console Application**

## 📂 Main Classes

### `Student`

Responsible for storing student information and managing the student's courses.

### `Course`

Represents a course with its name and number of hours.

## 🎯 Project Goal

The goal of this project is to strengthen my understanding of **C# Object-Oriented Programming** and apply OOP concepts in a practical console application while improving code organization, validation, and problem-solving skills.

---

🚀 **Part of my journey to becoming a Full Stack .NET Developer.**
============================================================================================
```mermaid
classDiagram
    class Student {
        -string _Name
        -int _Age
        +string Name
        +int Age
        +int Id
        +string Major
        +List~Course~ ocourse
        +Student()
        +Student(string name, int age, string major)
        +Student(Student oCopyStudent)
        +Print() void
        +AddCourse(Course course) void
        +PrintCoursec() void
    }

    class Course {
        +string Name
        +int Hours
        +Course(string name, int hours)
    }

    Student "1" -- "0..*" Course : contains
