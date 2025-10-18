using Microsoft.AspNetCore.Authentication.OAuth.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManegment.DTO.ClassDto;
using SchoolManegment.Models;
using SchoolManegment.Repository.ClassRepossitory;
using SchoolManegment.Repository.Student_Repository;
using SchoolManegment.Repository.Teacher_Repository;

namespace SchoolManegment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassController : ControllerBase
    {
        private readonly IClassRepo _class;
        private readonly ITeacher _teach;
        private readonly IStudent _stud;

        public ClassController(IClassRepo @class, ITeacher teach, IStudent stud)
        {
            _class = @class;
            _teach = teach;
            _stud = stud;
        }
        [HttpPost]
        public async Task<IActionResult> CreateClass(CreateClass dto)
        {
            var teid = await _teach.GetById(dto.TeacherId);
            if (teid == null)
                return NotFound();

            if (dto.Capacity <= 0)
                return BadRequest("Capacity <=0");
            var Class = new Classs
            {
                Name = dto.Name,
                Grede = dto.Grede,
                Capacity = dto.Capacity,
                TeacherId = dto.TeacherId
            };

            await _class.Add(Class);
            await _class.SavaChange();
            return Ok(new
            {
                Class.Id,

                Class.Name,
                Class.Grede,
                Class.Capacity,
                Class.TeacherId
            });

        }
        [HttpGet]
        public async Task<IActionResult> GetClass()
        {

            var c = await _class.GetAllClass();

            var clas = c.Select(x => new ReadClass
            {
                Id = x.Id,
                Name = x.Name,
                Grede = x.Grede,
                Capacity = x.Capacity,

                TotalCount = x.students.Count(),
                RemainingCapacity = x.Capacity - x.students.Count(),
                teachdto = x.teacher == null ? null : new TeachForClass
                {
                    Name = x.teacher.Name,
                    Email = x.teacher.Email,
                    Specialization = x.teacher.Specialization

                },
                Studentdto = x.students.Select(z => new StuForClass
                {
                    Name = z.Name
                }).ToList()
            }).OrderByDescending(x => x.TotalCount);

            return Ok(clas);
        }
        [HttpPut]
        public async Task<IActionResult> UpdateClass(int id, CreateClass dto)
        {
            var Is = await _class.GetById(id);
            if (Is == null)
                return NotFound();

           
            if (dto.Capacity < Is.Capacity)
                return BadRequest("U Cannot lowing the capacity");
             

            Is.Name = dto.Name;
            Is.TeacherId = dto.TeacherId;
            Is.Capacity = dto.Capacity;
            Is.Grede = dto.Grede;
            await _class.SavaChange();

            return Ok("Update Succsefully");

        }

    }
}
