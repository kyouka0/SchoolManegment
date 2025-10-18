using System.ComponentModel.DataAnnotations;

namespace SchoolManegment.Models
{
    public class Teacher
    {
        [Key]
        public int Id { get; set; }
        [Required]

        public string Name { get; set; }
        = string.Empty;
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string Specialization { get; set; } = string.Empty;
        public List<Classs>? Classses { get; set; }
    }
}
