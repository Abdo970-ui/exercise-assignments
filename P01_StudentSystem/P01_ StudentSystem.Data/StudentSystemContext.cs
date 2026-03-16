using Microsoft.EntityFrameworkCore;
using P01_StudentSystem.P01__StudentSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace P01_StudentSystem.P01__StudentSystem.Data
{
    internal class StudentSystemContext : DbContext
    {
    public DbSet<Student> Students {  get; set; }
    public DbSet<Course> courses { get; set; }
    public DbSet<Resource> Resources {  get; set; }
    public DbSet<Homework> Homeworks { get; set; }
    public DbSet<StudentCourse> studentCourses { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog = Student System;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;");


        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StudentCourse>()
                .HasKey(sc => new { sc.StudentId, sc.CourseId });
        }
    }
}
