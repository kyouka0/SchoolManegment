using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolManegment.Models
{
    public class Classs
    {
        [Key]
        public int Id { get; set; }
        [Required]
          public string Name { get; set; } = string.Empty;
        [Required]
        public  string Grede {  get; set; }= string.Empty;
        [Range(1,int.MaxValue)]

        public int Capacity { get; set; }
        [ForeignKey("TeacherId")]
        public int TeacherId { get; set; }
        public Teacher ?teacher { get; set; }
        public List<Student> ?students { get; set; }

    }
}
