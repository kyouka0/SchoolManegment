using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManegment.DTO.SubjectDto;
using SchoolManegment.DTO.Teacher;
using SchoolManegment.Models;
using SchoolManegment.Repository.Student_Repository;
using SchoolManegment.Repository.SubjectRepository;

namespace SchoolManegment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectController : ControllerBase
    {
        private readonly ISubject _sub;
        private readonly IStudent _student;

        public SubjectController(ISubject sub, IStudent student)
        {
            _sub = sub;
            _student = student;
        }
        [HttpPost]
        public async Task<IActionResult> AddSubject(CreateSubject dto)
        {
            var Sub = new Subject
            {
                Name = dto.Name,
                Code = dto.Code,
                Description = dto.Description,
                students = new List<Student>()
            };
            if (dto.studentsid != null && dto.studentsid.Any())
            {
                foreach (var item in dto.studentsid)
                {
                    var check = await _student.GetById(item);
                    if (check != null)
                    {
                        {
                            Sub.students.Add(check);
                        }
                    }
                }
            }

            await _sub.Add(Sub);
            await _sub.SavaChange();
            return Ok("Added Succesfully");
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var su = await _sub.GetSubjectsAsync();
            var subject = su.Select(x => new ReadSubject
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Code,
                Description = x.Description,
                TotalCount = x.students.Count(),

                studentsdto = x.students.Select(z => new ReadStudentfotTEACH
                {
                    Name = z.Name,
                    Email = z.Email,
                    Phone = z.Phone
                }).ToList()
            }).OrderByDescending(x => x.TotalCount).ToList();

            return Ok(subject);
        }
    }
}
