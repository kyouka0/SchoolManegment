using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace SchoolManegment.Models
{
    [Index(nameof(Code),IsUnique =true)]
    public class Subject
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;
        [Required]
        [MaxLength(100)]
        public string Description { get; set; }  = string.Empty;
        public List<Student>? students { get; set; }
    }
}
