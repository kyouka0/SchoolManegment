using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolManegment.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Phone]
        public string Phone { get; set; } = string.Empty;
        public Profille ?Profille { get; set; }
        [ForeignKey("ClasssId")]
        public int ClassId { get; set; }
        public Classs? classs { get; set; }
        public List<Subject>? Subjects { get; set; }

    }
}
