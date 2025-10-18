using SchoolManegment.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolManegment.DTO.Studentdto
{
    public class ReadStudent
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Phone]
        public string Phone { get; set; } = string.Empty;
        public int Totalstudent { get; set; }
     
        public ReadClassForsTUDENT? classsDTO { get; set; }
        public List<ReadSubforstident> ?Subdto {  get; set; }
    }

    public class ReadClassForsTUDENT
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string Grede { get; set; } = string.Empty;
        [Range(1, int.MaxValue)]

        public int Capacity { get; set; }
    }
    public class ReadSubforstident
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;
        [Required]
        [MaxLength(100)]
        public string Description { get; set; } = string.Empty;
    }
}
