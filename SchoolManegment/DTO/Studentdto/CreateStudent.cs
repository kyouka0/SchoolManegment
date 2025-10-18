using SchoolManegment.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolManegment.DTO.Studentdto
{
    public class CreateStudent
    {
        public string Name { get; set; } = string.Empty;
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Phone]
        public string Phone { get; set; } = string.Empty;
        public CreateStudentProfile? Profilledto { get; set; }
        public int ClassId { get; set; }
    }
    public class CreateStudentProfile
    {
        public string Name { get; set; }
    = string.Empty;
        [Required]
        [MaxLength(100)]
        public string Address { get; set; }
        = string.Empty;
        public DateOnly Type { get; set; }
    }
}
