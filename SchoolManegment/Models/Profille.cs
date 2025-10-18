using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolManegment.Models
{
    public class Profille
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        = string.Empty;
        [Required]
        [MaxLength(100)] 
        public string Address { get; set; }
        = string.Empty;
        public DateOnly Type { get; set; }
        [ForeignKey("StudentId")]
        public int  StudentId  { get; set; }
        public Student? Student {  get; set; }
    }
}
