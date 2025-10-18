using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolManegment.DTO.ClassDto
{
    public class CreateClass
    {
        public string Name { get; set; } = string.Empty;
        [Required]
        public string Grede { get; set; } = string.Empty;
        [Range(1, int.MaxValue)]

        public int Capacity { get; set; }
        public int TeacherId { get; set; }
    }
}
