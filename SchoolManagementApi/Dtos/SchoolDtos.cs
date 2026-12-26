using System.ComponentModel.DataAnnotations;

namespace SchoolManagementApi.Dtos
{
    public class ClassroomDto
    {
        [Required, StringLength(20, MinimumLength = 1)]
        public string Name { get; set; } = string.Empty;

        [Range(1, 12)]
        public int Grade { get; set; }

        [Range(1, 60)]
        public int Capacity { get; set; }
    }

    public class AssignSubjectDto
    {
        [Range(1, int.MaxValue)]
        public int SubjectId { get; set; }

        [Range(1, int.MaxValue)]
        public int TeacherId { get; set; }
    }

    public class SubjectDto
    {
        [Required, StringLength(50, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(10, MinimumLength = 2)]
        public string Code { get; set; } = string.Empty;

        [StringLength(300)]
        public string Description { get; set; } = string.Empty;

        [Range(1, 100)]
        public int PassMark { get; set; } = 50;
    }

    public class TeacherDto
    {
        [Required, StringLength(100, MinimumLength = 3)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, RegularExpression(@"^01[0125][0-9]{8}$", ErrorMessage = "Phone must be an Egyptian mobile number")]
        public string Phone { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int SubjectId { get; set; }

        [Required, MinLength(6)]
        public string Password { get; set; } = string.Empty;
    }

    public class StudentDto
    {
        [Required, StringLength(100, MinimumLength = 3)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, RegularExpression(@"^01[0125][0-9]{8}$", ErrorMessage = "Phone must be an Egyptian mobile number")]
        public string Phone { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }

        [StringLength(200)]
        public string Address { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int ClassroomId { get; set; }
    }

    public class MarkDto
    {
        [Range(1, int.MaxValue)]
        public int StudentId { get; set; }

        [Range(1, int.MaxValue)]
        public int SubjectId { get; set; }

        [Range(1, 2)]
        public int Term { get; set; }

        [Range(0, 100)]
        public decimal Score { get; set; }
    }

    public class AttendanceDto
    {
        [Range(1, int.MaxValue)]
        public int ClassroomId { get; set; }

        public DateTime Date { get; set; }

        public List<int> AbsentStudentIds { get; set; } = new();
    }

    public class SubjectResultDto
    {
        public string Subject { get; set; } = string.Empty;
        public decimal? Score { get; set; }
        public int PassMark { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class ReportCardDto
    {
        public int StudentId { get; set; }
        public string Student { get; set; } = string.Empty;
        public string Classroom { get; set; } = string.Empty;
        public int Term { get; set; }
        public List<SubjectResultDto> Subjects { get; set; } = new();
        public decimal Average { get; set; }
        public string Result { get; set; } = string.Empty;
        public int AttendanceDays { get; set; }
        public decimal AttendanceRate { get; set; }
    }
}
