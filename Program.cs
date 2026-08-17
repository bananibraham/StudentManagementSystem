using Microsoft.EntityFrameworkCore;

namespace StudentManagement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var context = new AppDbContext())
            {
                while (true)
                {
                    Console.Clear();

                    Console.WriteLine("=================================");
                    Console.WriteLine("   Student Management System");
                    Console.WriteLine("=================================");
                    Console.WriteLine("1. Student CRUD");
                    Console.WriteLine("2. Course CRUD");
                    Console.WriteLine("3. Instructor CRUD");
                    Console.WriteLine("4. Student Details");
                    Console.WriteLine("5. Course Details");
                    Console.WriteLine("6. All Students With Courses");
                    Console.WriteLine("7. All Courses With Instructor");
                    Console.WriteLine("8. All Instructors With Courses");
                    Console.WriteLine("9. Search Student By Name");
                    Console.WriteLine("10. Students Count Per Course");
                    Console.WriteLine("11. Courses Count Per Instructor");
                    Console.WriteLine("12. Exit");
                    Console.Write("Choose: ");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            StudentMenu(context);
                            break;

                        case "2":
                            CourseMenu(context);
                            break;

                        case "3":
                            InstructorMenu(context);
                            break;

                        case "4":
                            StudentDetails(context);
                            break;

                        case "5":
                            CourseDetails(context);
                            break;

                        case "6":
                            AllStudentsWithCourses(context);
                            break;

                        case "7":
                            AllCoursesWithInstructor(context);
                            break;

                        case "8":
                            AllInstructorsWithCourses(context);
                            break;

                        case "9":
                            SearchStudent(context);
                            break;

                        case "10":
                            StudentsCountPerCourse(context);
                            break;

                        case "11":
                            CoursesCountPerInstructor(context);
                            break;

                        case "12":
                            return;

                        default:
                            Console.WriteLine("Invalid choice.");
                            Pause();
                            break;
                    }
                }
            }
        }

        // =====================================================
        // STUDENT CRUD
        // =====================================================

        static void StudentMenu(AppDbContext context)
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("========== Student CRUD ==========");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Show Students");
                Console.WriteLine("3. Update Student");
                Console.WriteLine("4. Delete Student");
                Console.WriteLine("5. Back");
                Console.Write("Choose: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddStudent(context);
                        break;

                    case "2":
                        ShowStudents(context);
                        break;

                    case "3":
                        UpdateStudent(context);
                        break;

                    case "4":
                        DeleteStudent(context);
                        break;

                    case "5":
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        Pause();
                        break;
                }
            }
        }

        static void AddStudent(AppDbContext context)
        {
            Console.Clear();

            Console.WriteLine("=== Add Student ===");

            Console.Write("Name: ");
            string name = Console.ReadLine();

            Console.Write("Email: ");
            string email = Console.ReadLine();

            Console.Write("Age: ");
            int age = int.Parse(Console.ReadLine());

            Console.Write("Percentage: ");
            decimal percentage = decimal.Parse(Console.ReadLine());

            var student = new Student
            {
                Name = name,
                Email = email,
                Age = age,
                Percentage = percentage
            };

            context.Students.Add(student);
            context.SaveChanges();

            Console.WriteLine("Student added successfully!");
            Pause();
        }

        static void ShowStudents(AppDbContext context)
        {
            Console.Clear();

            var students = context.Students.ToList();

            Console.WriteLine("=== All Students ===");

            foreach (var student in students)
            {
                Console.WriteLine("---------------------------------");
                Console.WriteLine($"ID: {student.Id}");
                Console.WriteLine($"Name: {student.Name}");
                Console.WriteLine($"Email: {student.Email}");
                Console.WriteLine($"Age: {student.Age}");
                Console.WriteLine($"Percentage: {student.Percentage}");
            }

            Pause();
        }

        static void UpdateStudent(AppDbContext context)
        {
            Console.Clear();

            Console.Write("Enter Student ID: ");
            int id = int.Parse(Console.ReadLine());

            var student = context.Students.Find(id);

            if (student == null)
            {
                Console.WriteLine("Student not found.");
                Pause();
                return;
            }

            Console.Write($"Name ({student.Name}): ");
            string name = Console.ReadLine();

            Console.Write($"Email ({student.Email}): ");
            string email = Console.ReadLine();

            Console.Write($"Age ({student.Age}): ");
            string ageInput = Console.ReadLine();

            Console.Write($"Percentage ({student.Percentage}): ");
            string percentageInput = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(name))
                student.Name = name;

            if (!string.IsNullOrWhiteSpace(email))
                student.Email = email;

            if (!string.IsNullOrWhiteSpace(ageInput))
                student.Age = int.Parse(ageInput);

            if (!string.IsNullOrWhiteSpace(percentageInput))
                student.Percentage = decimal.Parse(percentageInput);

            context.SaveChanges();

            Console.WriteLine("Student updated successfully!");
            Pause();
        }

        static void DeleteStudent(AppDbContext context)
        {
            Console.Clear();

            Console.Write("Enter Student ID: ");
            int id = int.Parse(Console.ReadLine());

            var student = context.Students.Find(id);

            if (student == null)
            {
                Console.WriteLine("Student not found.");
                Pause();
                return;
            }

            context.Students.Remove(student);
            context.SaveChanges();

            Console.WriteLine("Student deleted successfully!");
            Pause();
        }

        // =====================================================
        // COURSE CRUD
        // =====================================================

        static void CourseMenu(AppDbContext context)
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("========== Course CRUD ==========");
                Console.WriteLine("1. Add Course");
                Console.WriteLine("2. Show Courses");
                Console.WriteLine("3. Update Course");
                Console.WriteLine("4. Delete Course");
                Console.WriteLine("5. Back");
                Console.Write("Choose: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddCourse(context);
                        break;

                    case "2":
                        ShowCourses(context);
                        break;

                    case "3":
                        UpdateCourse(context);
                        break;

                    case "4":
                        DeleteCourse(context);
                        break;

                    case "5":
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        Pause();
                        break;
                }
            }
        }

        static void AddCourse(AppDbContext context)
        {
            Console.Clear();

            Console.WriteLine("=== Add Course ===");

            Console.Write("Name: ");
            string name = Console.ReadLine();

            Console.Write("Description: ");
            string description = Console.ReadLine();

            Console.Write("Duration In Hours: ");
            int duration = int.Parse(Console.ReadLine());

            Console.Write("Instructor ID: ");
            int instructorId = int.Parse(Console.ReadLine());

            var instructor = context.Instructors.Find(instructorId);

            if (instructor == null)
            {
                Console.WriteLine("Instructor not found.");
                Pause();
                return;
            }

            var course = new Course
            {
                Name = name,
                Description = description,
                DurationInHours = duration,
                InstructorId = instructorId
            };

            context.Courses.Add(course);
            context.SaveChanges();

            Console.WriteLine("Course added successfully!");
            Pause();
        }

        static void ShowCourses(AppDbContext context)
        {
            Console.Clear();

            var courses = context.Courses
                .Include(c => c.Instructor)
                .ToList();

            Console.WriteLine("=== All Courses ===");

            foreach (var course in courses)
            {
                Console.WriteLine("---------------------------------");
                Console.WriteLine($"ID: {course.Id}");
                Console.WriteLine($"Name: {course.Name}");
                Console.WriteLine($"Description: {course.Description}");
                Console.WriteLine($"Duration: {course.DurationInHours} Hours");
                Console.WriteLine($"Instructor: {course.Instructor?.Name}");
            }

            Pause();
        }

        static void UpdateCourse(AppDbContext context)
        {
            Console.Clear();

            Console.Write("Enter Course ID: ");
            int id = int.Parse(Console.ReadLine());

            var course = context.Courses.Find(id);

            if (course == null)
            {
                Console.WriteLine("Course not found.");
                Pause();
                return;
            }

            Console.Write($"Name ({course.Name}): ");
            string name = Console.ReadLine();

            Console.Write($"Description ({course.Description}): ");
            string description = Console.ReadLine();

            Console.Write($"Duration ({course.DurationInHours}): ");
            string durationInput = Console.ReadLine();

            Console.Write($"Instructor ID ({course.InstructorId}): ");
            string instructorInput = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(name))
                course.Name = name;

            if (!string.IsNullOrWhiteSpace(description))
                course.Description = description;

            if (!string.IsNullOrWhiteSpace(durationInput))
                course.DurationInHours = int.Parse(durationInput);

            if (!string.IsNullOrWhiteSpace(instructorInput))
            {
                int instructorId = int.Parse(instructorInput);

                if (context.Instructors.Find(instructorId) == null)
                {
                    Console.WriteLine("Instructor not found.");
                    Pause();
                    return;
                }

                course.InstructorId = instructorId;
            }

            context.SaveChanges();

            Console.WriteLine("Course updated successfully!");
            Pause();
        }

        static void DeleteCourse(AppDbContext context)
        {
            Console.Clear();

            Console.Write("Enter Course ID: ");
            int id = int.Parse(Console.ReadLine());

            var course = context.Courses.Find(id);

            if (course == null)
            {
                Console.WriteLine("Course not found.");
                Pause();
                return;
            }

            context.Courses.Remove(course);
            context.SaveChanges();

            Console.WriteLine("Course deleted successfully!");
            Pause();
        }

        // =====================================================
        // INSTRUCTOR CRUD
        // =====================================================

        static void InstructorMenu(AppDbContext context)
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("======== Instructor CRUD ========");
                Console.WriteLine("1. Add Instructor");
                Console.WriteLine("2. Show Instructors");
                Console.WriteLine("3. Update Instructor");
                Console.WriteLine("4. Delete Instructor");
                Console.WriteLine("5. Back");
                Console.Write("Choose: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddInstructor(context);
                        break;

                    case "2":
                        ShowInstructors(context);
                        break;

                    case "3":
                        UpdateInstructor(context);
                        break;

                    case "4":
                        DeleteInstructor(context);
                        break;

                    case "5":
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        Pause();
                        break;
                }
            }
        }

        static void AddInstructor(AppDbContext context)
        {
            Console.Clear();

            Console.WriteLine("=== Add Instructor ===");

            Console.Write("Name: ");
            string name = Console.ReadLine();

            Console.Write("Email: ");
            string email = Console.ReadLine();

            Console.Write("Specialization: ");
            string specialization = Console.ReadLine();

            var instructor = new Instructor
            {
                Name = name,
                Email = email,
                Specialization = specialization
            };

            context.Instructors.Add(instructor);
            context.SaveChanges();

            Console.WriteLine("Instructor added successfully!");
            Pause();
        }

        static void ShowInstructors(AppDbContext context)
        {
            Console.Clear();

            var instructors = context.Instructors
                .Include(i => i.Courses)
                .ToList();

            Console.WriteLine("=== All Instructors ===");

            foreach (var instructor in instructors)
            {
                Console.WriteLine("---------------------------------");
                Console.WriteLine($"ID: {instructor.Id}");
                Console.WriteLine($"Name: {instructor.Name}");
                Console.WriteLine($"Email: {instructor.Email}");
                Console.WriteLine($"Specialization: {instructor.Specialization}");
                Console.WriteLine($"Courses Count: {instructor.Courses.Count}");
            }

            Pause();
        }

        static void UpdateInstructor(AppDbContext context)
        {
            Console.Clear();

            Console.Write("Enter Instructor ID: ");
            int id = int.Parse(Console.ReadLine());

            var instructor = context.Instructors.Find(id);

            if (instructor == null)
            {
                Console.WriteLine("Instructor not found.");
                Pause();
                return;
            }

            Console.Write($"Name ({instructor.Name}): ");
            string name = Console.ReadLine();

            Console.Write($"Email ({instructor.Email}): ");
            string email = Console.ReadLine();

            Console.Write($"Specialization ({instructor.Specialization}): ");
            string specialization = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(name))
                instructor.Name = name;

            if (!string.IsNullOrWhiteSpace(email))
                instructor.Email = email;

            if (!string.IsNullOrWhiteSpace(specialization))
                instructor.Specialization = specialization;

            context.SaveChanges();

            Console.WriteLine("Instructor updated successfully!");
            Pause();
        }

        static void DeleteInstructor(AppDbContext context)
        {
            Console.Clear();

            Console.Write("Enter Instructor ID: ");
            int id = int.Parse(Console.ReadLine());

            var instructor = context.Instructors.Find(id);

            if (instructor == null)
            {
                Console.WriteLine("Instructor not found.");
                Pause();
                return;
            }

            if (context.Courses.Any(c => c.InstructorId == id))
            {
                Console.WriteLine(
                    "Cannot delete instructor because they teach courses.");
                Pause();
                return;
            }

            context.Instructors.Remove(instructor);
            context.SaveChanges();

            Console.WriteLine("Instructor deleted successfully!");
            Pause();
        }

        // =====================================================
        // PART 4 - STUDENT DETAILS
        // =====================================================

        static void StudentDetails(AppDbContext context)
        {
            Console.Clear();

            Console.Write("Enter Student ID: ");
            int id = int.Parse(Console.ReadLine());

            var student = context.Students
                .Include(s => s.Courses)
                .ThenInclude(c => c.Instructor)
                .FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                Console.WriteLine("Student not found.");
                Pause();
                return;
            }

            Console.WriteLine();
            Console.WriteLine("========== Student Details ==========");
            Console.WriteLine($"Student: {student.Name}");
            Console.WriteLine($"Email: {student.Email}");
            Console.WriteLine($"Age: {student.Age}");
            Console.WriteLine($"Percentage: {student.Percentage}");

            Console.WriteLine();
            Console.WriteLine("Courses:");

            if (!student.Courses.Any())
            {
                Console.WriteLine("No courses enrolled.");
            }
            else
            {
                foreach (var course in student.Courses)
                {
                    Console.WriteLine("----------------------------");
                    Console.WriteLine($"Course: {course.Name}");
                    Console.WriteLine(
                        $"Instructor: {course.Instructor?.Name}");
                }
            }

            Pause();
        }

        // =====================================================
        // PART 5 - COURSE DETAILS
        // =====================================================

        static void CourseDetails(AppDbContext context)
        {
            Console.Clear();

            Console.Write("Enter Course ID: ");
            int id = int.Parse(Console.ReadLine());

            var course = context.Courses
                .Include(c => c.Instructor)
                .Include(c => c.Students)
                .FirstOrDefault(c => c.Id == id);

            if (course == null)
            {
                Console.WriteLine("Course not found.");
                Pause();
                return;
            }

            Console.WriteLine();
            Console.WriteLine("========== Course Details ==========");
            Console.WriteLine($"Course: {course.Name}");
            Console.WriteLine($"Duration: {course.DurationInHours} Hours");
            Console.WriteLine($"Description: {course.Description}");

            Console.WriteLine();
            Console.WriteLine("Instructor:");

            if (course.Instructor != null)
                Console.WriteLine(course.Instructor.Name);
            else
                Console.WriteLine("No Instructor");

            Console.WriteLine();
            Console.WriteLine("Students:");

            if (!course.Students.Any())
            {
                Console.WriteLine("No students enrolled.");
            }
            else
            {
                foreach (var student in course.Students)
                {
                    Console.WriteLine($"• {student.Name}");
                }
            }

            Pause();
        }

        // =====================================================
        // PART 6 - QUERY 1
        // All Students With Their Courses
        // =====================================================

        static void AllStudentsWithCourses(AppDbContext context)
        {
            Console.Clear();

            var students = context.Students
                .Include(s => s.Courses)
                .ToList();

            Console.WriteLine("=== All Students With Courses ===");

            foreach (var student in students)
            {
                Console.WriteLine("---------------------------------");
                Console.WriteLine($"Student: {student.Name}");

                if (!student.Courses.Any())
                {
                    Console.WriteLine("Courses: None");
                }
                else
                {
                    Console.WriteLine("Courses:");

                    foreach (var course in student.Courses)
                    {
                        Console.WriteLine($"- {course.Name}");
                    }
                }
            }

            Pause();
        }

        // =====================================================
        // PART 6 - QUERY 2
        // All Courses With Instructor
        // =====================================================

        static void AllCoursesWithInstructor(AppDbContext context)
        {
            Console.Clear();

            var courses = context.Courses
                .Include(c => c.Instructor)
                .ToList();

            Console.WriteLine("=== All Courses With Instructor ===");

            foreach (var course in courses)
            {
                Console.WriteLine("---------------------------------");
                Console.WriteLine($"Course: {course.Name}");
                Console.WriteLine(
                    $"Instructor: {course.Instructor?.Name ?? "None"}");
            }

            Pause();
        }

        // =====================================================
        // PART 6 - QUERY 3
        // All Instructors With Courses
        // =====================================================

        static void AllInstructorsWithCourses(AppDbContext context)
        {
            Console.Clear();

            var instructors = context.Instructors
                .Include(i => i.Courses)
                .ToList();

            Console.WriteLine("=== All Instructors With Courses ===");

            foreach (var instructor in instructors)
            {
                Console.WriteLine("---------------------------------");
                Console.WriteLine($"Instructor: {instructor.Name}");

                if (!instructor.Courses.Any())
                {
                    Console.WriteLine("Courses: None");
                }
                else
                {
                    foreach (var course in instructor.Courses)
                    {
                        Console.WriteLine($"- {course.Name}");
                    }
                }
            }

            Pause();
        }

        // =====================================================
        // PART 6 - QUERY 4
        // Search Student By Name
        // =====================================================

        static void SearchStudent(AppDbContext context)
        {
            Console.Clear();

            Console.Write("Enter Student Name: ");
            string name = Console.ReadLine();

            var students = context.Students
                .Where(s => s.Name.Contains(name))
                .Include(s => s.Courses)
                .ThenInclude(c => c.Instructor)
                .ToList();

            if (!students.Any())
            {
                Console.WriteLine("No students found.");
                Pause();
                return;
            }

            foreach (var student in students)
            {
                Console.WriteLine("---------------------------------");
                Console.WriteLine($"Student: {student.Name}");
                Console.WriteLine($"Email: {student.Email}");

                foreach (var course in student.Courses)
                {
                    Console.WriteLine(
                        $"Course: {course.Name} - Instructor: {course.Instructor?.Name}");
                }
            }

            Pause();
        }

        // =====================================================
        // PART 6 - QUERY 5
        // Number Of Students Per Course
        // =====================================================

        static void StudentsCountPerCourse(AppDbContext context)
        {
            Console.Clear();

            var courses = context.Courses
                .Include(c => c.Students)
                .ToList();

            Console.WriteLine("=== Students Count Per Course ===");

            foreach (var course in courses)
            {
                Console.WriteLine(
                    $"{course.Name} -> {course.Students.Count} students");
            }

            Pause();
        }

        // =====================================================
        // PART 6 - QUERY 6
        // Number Of Courses Per Instructor
        // =====================================================

        static void CoursesCountPerInstructor(AppDbContext context)
        {
            Console.Clear();

            var instructors = context.Instructors
                .Include(i => i.Courses)
                .ToList();

            Console.WriteLine("=== Courses Count Per Instructor ===");

            foreach (var instructor in instructors)
            {
                Console.WriteLine(
                    $"{instructor.Name} -> {instructor.Courses.Count} courses");
            }

            Pause();
        }

        // =====================================================
        // PAUSE
        // =====================================================

        static void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}