using SchoolManegment.DTO.Teacher;
using SchoolManegment.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolManegment.DTO.Profiledto
{
    public class ReadProfile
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
