using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManegment.DTO.Teacher;
using SchoolManegment.Models;
using SchoolManegment.Repository.ClassRepossitory;
using SchoolManegment.Repository.Teacher_Repository;

namespace SchoolManegment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        private readonly ITeacher _teach;
        private readonly IClassRepo _class;
        public TeacherController(ITeacher teach, IClassRepo __class)
        {
            _teach = teach;
            _class = __class;
        }
        [HttpPost]
        public async Task<IActionResult> AddTeacher(CreateTeacher dto)
        {
            var teach = new Teacher
            {
                Name = dto.Name,
                Email = dto.Email,
                Specialization = dto.Specialization,
                Classses = new List<Classs>()
            };
            if (dto.ClassIds != null && dto.ClassIds.Any())
            {
                foreach (var item in dto.ClassIds)
                {
                    var checkid = await _class.GetById(item);
                    if (checkid != null)
                    {
                        teach.Classses.Add(checkid);
                    }
                }
            }
            await _teach.Add(teach);
            await _teach.SavaChange();

            return Ok("Teacher Added Succesfully");
        }
        [HttpGet]
        public async Task<IActionResult> GetTeach()
        {
            var t = await _teach.GetTeachersAsync();
            var Teach = t.Select(x => new ReadTeacher
            {
                Id = x.Id,
                Name = x.Name,
                Email = x.Email,
                Specialization = x.Specialization,

                ClasssesDTO = x.Classses.Select(z => new ReadClassFortEACH
                {
                    Id = z.Id,
                    Name = z.Name,
                    Grede = z.Grede,
                    Capacity = z.Capacity,

                }).ToList(),
                TotalCount = x.Classses.Sum(x => x.students.Count)


            }).OrderByDescending(x=> x.TotalCount);

            return Ok(Teach);
        }



        [HttpDelete]
        public async Task <IActionResult> Delete(int id)
        {
            var get = await _teach.GetById(id);
            if (get == null)
                return NotFound();

            var t = await _teach.IsActive(id);

            if (t)
                return BadRequest("u cannot delete this teacher");

            await _teach.Delete(get);
            await _teach.SavaChange();

            return NoContent();


        }
    }
}
