// See https://aka.ms/new-console-template for more information

//  Student Management System

using System;
using System.Collections.Generic;

class Student
{
    public int Id { get; set;}
    public string Name { get; set; }
    public int Age { get; set; }

    public Student(int id, string name, int age)
    {
        Id = id;
        Name = name;
        Age = age;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"ID: {Id}, Name: {Name}, Age: {Age}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        List<Student> students = new List<Student>();  // store all the student here
        int choice;

        do
        {
            Console.WriteLine("\n=== Student Management System ===");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. View All Students");
            Console.WriteLine("3. Search Student");
            Console.WriteLine("4. Remove Student");
            Console.WriteLine("5. Exit");
            Console.Write("Enter your choice: ");

            choice = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine();

            switch (choice)
            {
                case 1:
                    AddStudent(students);
                    break;

                case 2:
                    ViewAllStudents(students);
                    break;  

                case 3:
                    SearchStudent(students);
                    break;

                case 4:
                    RemoveStudent(students);
                    break;

                case 5:
                    Console.WriteLine("Exiting the program. Goodbye!");
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }while(choice != 5);

        static void AddStudent(List<Student> students)
        {
            Console.Write("Enter Student ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Student Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Student Age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            students.Add(new Student(id, name, age));
            Console.WriteLine("Student added successfully.");
        }

        static void ViewAllStudents(List<Student> students)
        {
            Console.WriteLine("=== All Students ===");
            foreach (var student in students)
            {
                student.DisplayInfo();
            }
        }

        static void SearchStudent(List<Student> students)
        {
            Console.Write("Enter Student ID to search: ");
            int id = Convert.ToInt32(Console.ReadLine());

            var student = students.Find(s => s.Id == id);
            if (student != null)
            {
                student.DisplayInfo();
            }
            else
            {
                Console.WriteLine("Student not found.");
            }
        }

        static void RemoveStudent(List<Student> students)
        {
            Console.Write("Enter Student ID to remove: ");
            int id = Convert.ToInt32(Console.ReadLine());

            var student = students.Find(s => s.Id == id);
            if (student != null)
            {
                students.Remove(student);
                Console.WriteLine("Student removed successfully.");
            }
            else
            {
                Console.WriteLine("Student not found.");
            }
        }
    }
}