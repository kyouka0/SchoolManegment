using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManegment.DTO.Studentdto;
using SchoolManegment.Models;
using SchoolManegment.Repository.ClassRepossitory;
using SchoolManegment.Repository.Student_Repository;

namespace SchoolManegment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudent _Student;
        private readonly IClassRepo _classRepo;

        public StudentController(IStudent student, IClassRepo classRepo)
        {
            _Student = student;
            _classRepo = classRepo;
        }

        [HttpPost]
        public async Task<IActionResult> AddnewStudnet(CreateStudent dto)
        {
            var classid = await _classRepo.GetById(dto.ClassId);

            if (classid == null)
                return NotFound();

            var student = new Student
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                ClassId = dto.ClassId,
                Profille = new Profille
                {
                    Name = dto.Profilledto.Name,
                    Address = dto.Profilledto.Address,
                    Type = dto.Profilledto.Type
                }
            };

            await _Student.Add(student);
            await _Student.SavaChange();
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStudent()
        {
            var stu = await _Student.GetAll();
            var student = stu.Select(x => new ReadStudent
            {
                Id = x.Id,
                Name = x.Name,
                Email = x.Email,
                Phone = x.Phone,

                classsDTO = x.classs == null ? null : new ReadClassForsTUDENT
                {
                    Id = x.classs.Id,
                    Name = x.classs.Name,
                    Grede = x.classs.Grede,
                    Capacity = x.classs.Capacity
                },
                Subdto = x.Subjects.Select(a => new ReadSubforstident
                {
                    Id = a.Id,
                    Name = a.Name,
                    Description = a.Description,
                    Code = a.Code

                }).ToList()
            }).ToList();

            var gro = student.GroupBy(x => x.classsDTO.Grede).Select(x => new
            {
                StudentCount = x.Count(),
                Greats = x.Key,
                students = x.ToList(),

            });


            return Ok(gro);
        }
        [HttpGet("ById")]
        public async Task<IActionResult> GetById(int id)
        {
            var Stu = await _Student.DDetailsFotStudent(id);
            var student = new ReadDetailsFotStudent
            {
                Id = Stu.Id,
                Name = Stu.Name,
                Email = Stu.Email,
                Phone = Stu.Phone,
                Profilledto = Stu.Profille == null ? null : new ProfileDetailsFotStudent
                {
                    Name = Stu.Profille.Name,
                    Address = Stu.Profille.Address,
                    Type = Stu.Profille.Type

                },
                classdto = Stu.classs == null ? null : new ClassDetailsFotStudent
                {
                    Id = Stu.classs.Id,
                    Name = Stu.classs.Name,
                    Grede = Stu.classs.Grede,
                    Capacity = Stu.classs.Capacity
                },
                Subjectsdto = Stu.Subjects?.Select(x => new SubjectDetailsFotStudent
                {
                    Name = x.Name,
                    Code = x.Code,
                    Description = x.Description
                }).ToList()
            };
            return Ok(student);
        }
        [HttpPut]
       public async Task<IActionResult> Update(int id ,CreateStudent dto)
        {
            var stid = await _Student.GetById(id);

            if (stid == null)
                return NotFound();

            if (stid.Profille==null)
            {
                stid.Profille = new Profille();
            }

            stid.Name = dto.Name;
            stid.Email = dto.Email;
             stid.ClassId = dto.ClassId;
            stid.Profille.Address = dto.Profilledto.Address;
            stid.Profille.Type = dto.Profilledto.Type;
            await _Student.Update(stid);
            await _Student.SavaChange();
            return Ok("Updated Succsefully");
            
        }
    }
}
