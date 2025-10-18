using System.ComponentModel.DataAnnotations;

namespace SchoolManegment.DTO.ClassDto
{
    public class ReadClass
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string Grede { get; set; } = string.Empty;
        [Range(1, int.MaxValue)]

        public int Capacity { get; set; }
        public int TotalCount { get; set; }
        public int RemainingCapacity { get;set; }
        public TeachForClass ?  teachdto { get; set; }
        public List<StuForClass> ? Studentdto { get; set; }
    }
    public class TeachForClass
    {
        public string Name { get; set; }
       = string.Empty;
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string Specialization { get; set; } = string.Empty;
    }
    public class StuForClass
    {
        public string Name { get; set; }=string.Empty;
    }
}
