using SchoolManegment.DTO.Teacher;
using System.ComponentModel.DataAnnotations;

namespace SchoolManegment.DTO.Profiledto
{
    public class ReadOnProfile
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        = string.Empty;
        [Required]
        [MaxLength(100)]
        public string Address { get; set; }
        = string.Empty;
        public DateOnly Type { get; set; }

        public ReadStudentfotTEACH? Studentdto { get; set; }
    }
}
