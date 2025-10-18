using SchoolManegment.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolManegment.DTO.Studentdto
{
    public class ReadDetailsFotStudent
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Phone]
        public string Phone { get; set; } = string.Empty;
        public ProfileDetailsFotStudent? Profilledto { get; set; }

        public ClassDetailsFotStudent? classdto { get; set; }
        public List<SubjectDetailsFotStudent>? Subjectsdto { get; set; }
    }
    public class ClassDetailsFotStudent
    {

        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string Grede { get; set; } = string.Empty;
        [Range(1, int.MaxValue)]

        public int Capacity { get; set; }
    }

    public class ProfileDetailsFotStudent
    {
        [Required]
        public string Name { get; set; }
    = string.Empty;
        [Required]
        [MaxLength(100)]
        public string Address { get; set; }
        = string.Empty;
        public DateOnly Type { get; set; }
    }
    public class SubjectDetailsFotStudent
    {
        public string Name { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;
        [Required]
        [MaxLength(100)]
        public string Description { get; set; } = string.Empty;
    }
}


