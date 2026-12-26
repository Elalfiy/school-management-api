using SchoolManagementApi.Data;
using SchoolManagementApi.Dtos;
using SchoolManagementApi.Models;
using Microsoft.EntityFrameworkCore;

namespace SchoolManagementApi.Services
{
    public class SchoolException : Exception
    {
        public SchoolException(string message) : base(message) { }
    }

    public class SchoolService
    {
        private readonly SchoolDbContext db;

        public SchoolService(SchoolDbContext db)
        {
            this.db = db;
        }

        public async Task<Student> AddStudentAsync(StudentDto dto)
        {
            var email = dto.Email.Trim().ToLower();
            if (await db.Students.AnyAsync(s => s.Email == email))
                throw new SchoolException("This email is already used by another student");

            CheckAge(dto.DateOfBirth);
            await CheckCapacityAsync(dto.ClassroomId);

            var student = new Student
            {
                FullName = dto.FullName.Trim(),
                Email = email,
                Phone = dto.Phone,
                DateOfBirth = dto.DateOfBirth.Date,
                Address = dto.Address.Trim(),
                ClassroomId = dto.ClassroomId
            };
            db.Students.Add(student);
            await db.SaveChangesAsync();
            return student;
        }

        public async Task UpdateStudentAsync(int id, StudentDto dto)
        {
            var student = await db.Students.FindAsync(id) ?? throw new KeyNotFoundException();
            var email = dto.Email.Trim().ToLower();
            if (await db.Students.AnyAsync(s => s.Email == email && s.Id != id))
                throw new SchoolException("This email is already used by another student");

            CheckAge(dto.DateOfBirth);
            if (student.ClassroomId != dto.ClassroomId)
            {
                await CheckCapacityAsync(dto.ClassroomId);
                var oldMarks = db.Marks.Where(m => m.StudentId == id);
                db.Marks.RemoveRange(oldMarks);
            }

            student.FullName = dto.FullName.Trim();
            student.Email = email;
            student.Phone = dto.Phone;
            student.DateOfBirth = dto.DateOfBirth.Date;
            student.Address = dto.Address.Trim();
            student.ClassroomId = dto.ClassroomId;
            await db.SaveChangesAsync();
        }

        public async Task AssignSubjectAsync(int classroomId, AssignSubjectDto dto)
        {
            if (!await db.Classrooms.AnyAsync(c => c.Id == classroomId))
                throw new KeyNotFoundException();
            var teacher = await db.Teachers.FindAsync(dto.TeacherId) ?? throw new SchoolException("Teacher not found");
            if (!await db.Subjects.AnyAsync(s => s.Id == dto.SubjectId))
                throw new SchoolException("Subject not found");
            if (teacher.SubjectId != dto.SubjectId)
                throw new SchoolException("This teacher does not teach this subject");

            var current = await db.ClassSubjects.FirstOrDefaultAsync(c => c.ClassroomId == classroomId && c.SubjectId == dto.SubjectId);
            if (current == null)
                db.ClassSubjects.Add(new ClassSubject { ClassroomId = classroomId, SubjectId = dto.SubjectId, TeacherId = dto.TeacherId });
            else
                current.TeacherId = dto.TeacherId;
            await db.SaveChangesAsync();
        }

        public async Task<Mark> SaveMarkAsync(MarkDto dto, AppUser user)
        {
            var student = await db.Students.FindAsync(dto.StudentId) ?? throw new SchoolException("Student not found");
            var classSubject = await db.ClassSubjects.FirstOrDefaultAsync(c => c.ClassroomId == student.ClassroomId && c.SubjectId == dto.SubjectId)
                ?? throw new SchoolException("This subject is not taught in the student's class");

            if (user.Role != "Admin" && classSubject.TeacherId != user.TeacherId)
                throw new UnauthorizedAccessException("Only the teacher of this subject in this class can enter its marks");

            var mark = await db.Marks.FirstOrDefaultAsync(m => m.StudentId == dto.StudentId && m.SubjectId == dto.SubjectId && m.Term == dto.Term);
            if (mark == null)
            {
                mark = new Mark { StudentId = dto.StudentId, SubjectId = dto.SubjectId, Term = dto.Term };
                db.Marks.Add(mark);
            }
            mark.Score = dto.Score;
            mark.UpdatedAt = DateTime.Now;
            await db.SaveChangesAsync();
            return mark;
        }

        public async Task<int> TakeAttendanceAsync(AttendanceDto dto)
        {
            var date = dto.Date.Date;
            if (date > DateTime.Today)
                throw new SchoolException("Attendance can't be taken for a future day");
            if (date.DayOfWeek == DayOfWeek.Friday)
                throw new SchoolException("Friday is a school holiday");

            var studentIds = await db.Students.Where(s => s.ClassroomId == dto.ClassroomId).Select(s => s.Id).ToListAsync();
            if (studentIds.Count == 0)
                throw new SchoolException("This class has no students");
            if (dto.AbsentStudentIds.Any(id => !studentIds.Contains(id)))
                throw new SchoolException("Some absent students are not in this class");
            if (await db.Attendance.AnyAsync(a => studentIds.Contains(a.StudentId) && a.Date == date))
                throw new SchoolException("Attendance for this class was already taken on this day");

            foreach (var id in studentIds)
                db.Attendance.Add(new Attendance { StudentId = id, Date = date, IsPresent = !dto.AbsentStudentIds.Contains(id) });
            await db.SaveChangesAsync();
            return studentIds.Count - dto.AbsentStudentIds.Distinct().Count();
        }

        public async Task<ReportCardDto> ReportCardAsync(int studentId, int term)
        {
            var student = await db.Students
                .Include(s => s.Classroom).ThenInclude(c => c!.Subjects).ThenInclude(cs => cs.Subject)
                .Include(s => s.Marks)
                .Include(s => s.Attendance)
                .FirstOrDefaultAsync(s => s.Id == studentId) ?? throw new KeyNotFoundException();

            var report = new ReportCardDto
            {
                StudentId = student.Id,
                Student = student.FullName,
                Classroom = student.Classroom!.Name,
                Term = term
            };

            foreach (var cs in student.Classroom.Subjects.OrderBy(s => s.Subject!.Name))
            {
                var mark = student.Marks.FirstOrDefault(m => m.SubjectId == cs.SubjectId && m.Term == term);
                report.Subjects.Add(new SubjectResultDto
                {
                    Subject = cs.Subject!.Name,
                    Score = mark?.Score,
                    PassMark = cs.Subject.PassMark,
                    Status = mark == null ? "No mark yet" : mark.Score >= cs.Subject.PassMark ? "Passed" : "Failed"
                });
            }

            var scored = report.Subjects.Where(s => s.Score.HasValue).ToList();
            report.Average = scored.Count == 0 ? 0 : Math.Round(scored.Average(s => s.Score!.Value), 2);
            if (scored.Count < report.Subjects.Count)
                report.Result = "Incomplete";
            else
                report.Result = scored.All(s => s.Status == "Passed") ? "Passed" : "Failed";

            report.AttendanceDays = student.Attendance.Count;
            report.AttendanceRate = report.AttendanceDays == 0 ? 0
                : Math.Round((decimal)(100 * student.Attendance.Count(a => a.IsPresent)) / report.AttendanceDays, 1);
            return report;
        }

        public async Task<List<object>> RankingAsync(int classroomId, int term)
        {
            if (!await db.Classrooms.AnyAsync(c => c.Id == classroomId))
                throw new KeyNotFoundException();
            var ids = await db.Students.Where(s => s.ClassroomId == classroomId).Select(s => s.Id).ToListAsync();
            var cards = new List<ReportCardDto>();
            foreach (var id in ids)
                cards.Add(await ReportCardAsync(id, term));

            return cards
                .OrderByDescending(c => c.Average)
                .ThenBy(c => c.Student)
                .Select((c, i) => (object)new { Rank = i + 1, c.StudentId, c.Student, c.Average, c.Result })
                .ToList();
        }

        private static void CheckAge(DateTime dateOfBirth)
        {
            var age = DateTime.Today.Year - dateOfBirth.Year;
            if (dateOfBirth.Date > DateTime.Today.AddYears(-age))
                age--;
            if (age < 5 || age > 20)
                throw new SchoolException("Student age must be between 5 and 20 years");
        }

        private async Task CheckCapacityAsync(int classroomId)
        {
            var classroom = await db.Classrooms.FindAsync(classroomId) ?? throw new SchoolException("Class not found");
            var count = await db.Students.CountAsync(s => s.ClassroomId == classroomId);
            if (count >= classroom.Capacity)
                throw new SchoolException($"Class {classroom.Name} is full ({classroom.Capacity} students)");
        }
    }
}
