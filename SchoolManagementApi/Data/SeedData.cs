using SchoolManagementApi.Models;

namespace SchoolManagementApi.Data
{
    public static class SeedData
    {
        public static void Add(SchoolDbContext db)
        {
            if (db.Users.Any())
                return;

            var password = BCrypt.Net.BCrypt.HashPassword("123456");
            db.Users.Add(new AppUser { FullName = "Youssef Elalfy", Email = "youssefelalfiy1@gmail.com", PasswordHash = password, Role = "Admin" });

            var subjects = new List<Subject>
            {
                new Subject { Name = "Mathematics", Code = "MATH", Description = "Numbers, algebra and geometry" },
                new Subject { Name = "Science", Code = "SCI", Description = "Physics, chemistry and biology basics" },
                new Subject { Name = "English", Code = "ENG", Description = "Reading, writing and grammar" },
                new Subject { Name = "Arabic", Code = "ARB", Description = "Reading, writing and grammar" }
            };
            db.Subjects.AddRange(subjects);

            var teachers = new List<Teacher>();
            for (int i = 0; i < subjects.Count; i++)
            {
                var teacher = new Teacher { FullName = $"Test Teacher {i + 1}", Email = $"teacher{i + 1}@school.test", Phone = $"0100000000{i + 1}", Subject = subjects[i] };
                teachers.Add(teacher);
                db.Users.Add(new AppUser { FullName = teacher.FullName, Email = teacher.Email, PasswordHash = password, Role = "Teacher", Teacher = teacher });
            }
            db.Teachers.AddRange(teachers);

            var classA = new Classroom { Name = "1-A", Grade = 1, Capacity = 30 };
            var classB = new Classroom { Name = "2-A", Grade = 2, Capacity = 30 };
            db.Classrooms.AddRange(classA, classB);

            for (int i = 0; i < subjects.Count; i++)
                db.ClassSubjects.Add(new ClassSubject { Classroom = classA, Subject = subjects[i], Teacher = teachers[i] });
            db.ClassSubjects.Add(new ClassSubject { Classroom = classB, Subject = subjects[0], Teacher = teachers[0] });
            db.ClassSubjects.Add(new ClassSubject { Classroom = classB, Subject = subjects[2], Teacher = teachers[2] });

            for (int i = 1; i <= 6; i++)
                db.Students.Add(new Student { FullName = $"Test Student {i}", Email = $"student{i}@school.test", Phone = $"0110000000{i}", DateOfBirth = new DateTime(2018, i, 10), Address = "6th of October, Giza", Classroom = classA });

            var older = new List<Student>();
            for (int i = 7; i <= 10; i++)
            {
                var s = new Student { FullName = $"Test Student {i}", Email = $"student{i}@school.test", Phone = $"011000000{i:00}", DateOfBirth = new DateTime(2017, i, 5), Address = "6th of October, Giza", Classroom = classB };
                older.Add(s);
                db.Students.Add(s);
            }

            var math = new[] { 92, 78, 65, 44 };
            var english = new[] { 85, 70, 58, 47 };
            for (int i = 0; i < older.Count; i++)
            {
                db.Marks.Add(new Mark { Student = older[i], Subject = subjects[0], Term = 1, Score = math[i] });
                db.Marks.Add(new Mark { Student = older[i], Subject = subjects[2], Term = 1, Score = english[i] });
            }

            db.SaveChanges();
        }
    }
}
