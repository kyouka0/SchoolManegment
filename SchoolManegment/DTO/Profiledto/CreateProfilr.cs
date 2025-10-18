using System.ComponentModel.DataAnnotations;

namespace SchoolManegment.DTO.Profiledto
{
    public class CreateProfilr
    {
        public string Name { get; set; }
    = string.Empty;
        [Required]
        [MaxLength(100)]
        public string Address { get; set; }
        = string.Empty;
        public DateOnly Type { get; set; }
        public int StudentId { get; set; }

    }
}
