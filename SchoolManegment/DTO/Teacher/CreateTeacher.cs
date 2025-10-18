using System.ComponentModel.DataAnnotations;

namespace SchoolManegment.DTO.Teacher
{
    public class CreateTeacher
    {
        public string Name { get; set; }
                = string.Empty;
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string Specialization { get; set; } = string.Empty;
        public List <int> ?ClassIds { get; set; }

    }
}
