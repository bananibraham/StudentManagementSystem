using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace StudentManagement
{
    public class StudentConfig : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.HasKey(s => s.Id);

            builder.Property(s => s.Name)
                   .HasColumnName("Name");

            builder.Property(s => s.Percentage)
                   .HasPrecision(4, 2);

            builder.ToTable("Students", t =>
            {
                t.HasCheckConstraint(
                    "CK_Student_Age",
                    "[Age] >= 16");

                t.HasCheckConstraint(
                    "CK_Student_Email",
                    "[Email] LIKE '%@%._%'");
            });

            builder.HasData(
                new Student
                {
                    Id = 1,
                    Name = "Ahmed Ali",
                    Email = "ahmed@gmail.com",
                    Age = 20,
                    Percentage = 85.50m
                },
                new Student
                {
                    Id = 2,
                    Name = "Sara Mohamed",
                    Email = "sara@gmail.com",
                    Age = 19,
                    Percentage = 90.25m
                },
                new Student
                {
                    Id = 3,
                    Name = "Omar Hassan",
                    Email = "omar@gmail.com",
                    Age = 21,
                    Percentage = 78.75m
                },
                new Student
                {
                    Id = 4,
                    Name = "Mariam Ahmed",
                    Email = "mariam@gmail.com",
                    Age = 18,
                    Percentage = 92.00m
                },
                new Student
                {
                    Id = 5,
                    Name = "Youssef Samir",
                    Email = "youssef@gmail.com",
                    Age = 22,
                    Percentage = 81.50m
                },
                new Student
                {
                    Id = 6,
                    Name = "Nour Khaled",
                    Email = "nour@gmail.com",
                    Age = 20,
                    Percentage = 88.25m
                },
                new Student
                {
                    Id = 7,
                    Name = "Adam Mostafa",
                    Email = "adam@gmail.com",
                    Age = 23,
                    Percentage = 76.50m
                },
                new Student
                {
                    Id = 8,
                    Name = "Laila Mahmoud",
                    Email = "laila@gmail.com",
                    Age = 19,
                    Percentage = 95.75m
                },
                new Student
                {
                    Id = 9,
                    Name = "Kareem Tarek",
                    Email = "kareem@gmail.com",
                    Age = 21,
                    Percentage = 84.00m
                },
                new Student
                {
                    Id = 10,
                    Name = "Hana Ibrahim",
                    Email = "hana@gmail.com",
                    Age = 18,
                    Percentage = 89.50m
                }
            );
        }
    }
}