using SchoolManegment.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolManegment.DTO.Teacher
{
    public class ReadTeacher
    {
        public int Id { get; set; }
        [Required]

        public string Name { get; set; }
        = string.Empty;
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        public int TotalCount { get; set; }

        [Required]
        public string Specialization { get; set; } = string.Empty;
        public List<ReadClassFortEACH>? ClasssesDTO { get; set; }
    }
    public class ReadClassFortEACH
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string Grede { get; set; } = string.Empty;
        [Range(1, int.MaxValue)]

        public int Capacity { get; set; }

    }
    public class ReadStudentfotTEACH
    {
        public string Name { get; set; } = string.Empty;
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Phone]
        public string Phone { get; set; } = string.Empty;
    }
}
