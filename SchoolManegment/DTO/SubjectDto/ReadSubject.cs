using SchoolManegment.DTO.Teacher;
using SchoolManegment.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolManegment.DTO.SubjectDto
{
    public class ReadSubject
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;
        [Required]
        [MaxLength(100)]
        public string Description { get; set; } = string.Empty; 
        public int TotalCount { get; set; }
        public List<ReadStudentfotTEACH>? studentsdto { get; set; }
    }

}
