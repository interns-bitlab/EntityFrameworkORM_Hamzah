using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

using var db = new SchoolDbContext();

// MENU
bool running = true;
while (running)
{
    Console.Clear();
    Console.WriteLine("STUDENTS MENU");
    Console.WriteLine("1. View All Students");
    Console.WriteLine("2. Add Student");
    Console.WriteLine("3. Update Student");
    Console.WriteLine("4. Delete Student");
    Console.WriteLine("5. Exit");
    Console.Write("\nYour Choice: ");

    string choice = Console.ReadLine();
    switch (choice)
    {
        case "1": ViewAll(); break;
        case "2": AddStudent(); break;
        case "3": Update(); break;
        case "4": Delete(); break;
        case "5": running = false; break;
        default:
            Console.WriteLine("Invalid Choice. Press any key...");
            Console.ReadKey();
            break;
    }
}
Console.WriteLine("Goodbye!");

// READ
void ViewAll()
{
    Console.Clear();
    Console.WriteLine(" ALL STUDENTS \n");

    using var db = new SchoolDbContext();
    var students = db.Students.ToList();

    if (!students.Any())
        Console.WriteLine("No Students...");
    else
        foreach (var s in students)
            Console.WriteLine($" [{s.Id}] {s.Name} | Email: {s.Email} | Age: {s.Age}");

    Console.WriteLine("Press any key to return...");
    Console.ReadKey();
}

// CREATE
void AddStudent()
{
    Console.Clear();
    Console.WriteLine("ADD NEW STUDENT \n");

    Console.Write("Name: ");
    string name = Console.ReadLine();

    Console.Write("Email: ");
    string email = Console.ReadLine();

    Console.Write("Age: ");
    int age = int.Parse(Console.ReadLine());

    using var db = new SchoolDbContext();
    db.Students.Add(new Student { Name = name, Email = email, Age = age });
    db.SaveChanges();

    Console.WriteLine($"\n Student '{name}' added successfully!");
    Console.WriteLine("Press any key to return...");
    Console.ReadKey();
}

// UPDATE
void Update()
{
    Console.Clear();
    Console.WriteLine(" UPDATE STUDENT \n");

    using var db = new SchoolDbContext();

    foreach (var s in db.Students.ToList())
        Console.WriteLine($" [{s.Id}] {s.Name} | {s.Email} | {s.Age} ");

    Console.Write("Enter ID to update: ");
    int id = int.Parse(Console.ReadLine());

    var student = db.Students.Find(id);
    if (student == null)
    {
        Console.WriteLine("\n ID not found");
        Console.ReadKey();
        return;
    }

    Console.Write("New Name: ");
    student.Name = Console.ReadLine();

    Console.Write("New Email: ");
    student.Email = Console.ReadLine();

    Console.Write("New Age: ");
    student.Age = int.Parse(Console.ReadLine());

    db.SaveChanges();
    Console.WriteLine("Student Updated!");
    Console.WriteLine("Press any key to return...");
    Console.ReadKey();
}

// DELETE
void Delete()
{
    Console.Clear();
    Console.WriteLine(" DELETE STUDENT \n");

    using var db = new SchoolDbContext();

    foreach (var s in db.Students.ToList())
        Console.WriteLine($" [{s.Id}] {s.Name} | {s.Email} | {s.Age}");

    Console.Write("\n Enter ID to delete: ");
    int id = int.Parse(Console.ReadLine());

    var student = db.Students.Find(id);
    if (student == null)
    {
        Console.WriteLine("\n ID not found");
        Console.ReadKey();
        return;
    }

    Console.Write("Are you sure? (Y/N): ");
    if (Console.ReadLine().ToLower() != "y")
    {
        Console.WriteLine("Cancelled");
        Console.ReadKey();
        return;
    }

    db.Students.Remove(student);
    db.SaveChanges();
    Console.WriteLine("\n Student deleted");
    Console.WriteLine("Press any key to return...");
    Console.ReadKey();
}