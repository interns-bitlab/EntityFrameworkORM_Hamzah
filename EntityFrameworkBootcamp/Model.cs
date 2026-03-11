using Microsoft.EntityFrameworkCore;
using System;
public class SchoolDbContext : DbContext
{
    public DbSet<Student> Students { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer("Server=MSI\\SQLEXPRESS;Database=SchoolDB;Trusted_Connection=true;TrustServerCertificate=true;");
    }
}

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public int Age { get; set; }
}