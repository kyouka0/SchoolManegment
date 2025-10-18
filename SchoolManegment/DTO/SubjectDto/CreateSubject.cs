using SchoolManegment.Models;
using System.ComponentModel.DataAnnotations;

namespace SchoolManegment.DTO.SubjectDto
{
    public class CreateSubject
    {

        public string Name { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;
        [Required]
        [MaxLength(100)]
        public string Description { get; set; } = string.Empty;
        public List<int>? studentsid { get; set; }
    }

}
