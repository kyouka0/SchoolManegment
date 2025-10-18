using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManegment.DTO.Profiledto;
using SchoolManegment.DTO.Teacher;
using SchoolManegment.Models;
using SchoolManegment.Repository.ProfileRepository;
using SchoolManegment.Repository.Student_Repository;

namespace SchoolManegment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfileController : ControllerBase
    {
        private readonly IProfile _profile;
        private readonly IStudent _student;

        public ProfileController(IProfile profile, IStudent student)
        {
            _profile = profile;
            _student = student;
        }
        [HttpPost]
        public async Task<IActionResult> CreateProfile(CreateProfilr dto)
        {
            var s = await _student.GetById(dto.StudentId);
            if (s == null)
                return NotFound();

            var pro = await _profile.GetProfilles();
            if (pro.Any(x => x.StudentId == s.Id))
                return BadRequest("This student arleady has a profile ");

            var Profile = new Profille
            {
                Name = dto.Name,
                Address = dto.Address,
                Type = dto.Type,
                StudentId = dto.StudentId,

            };
            await _profile.Add(Profile);
            await _profile.SavaChange();
            return Ok(new
            {
                Profile.Name,
                Profile.Address,
                Profile.Type,
                Profile.StudentId
            });


        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var pro = await _profile.GetProfilles();
            var profile = pro.Select(x => new ReadProfile
            {
                Id = x.Id,
                Name = x.Name,
                Address = x.Address,
                Type = x.Type,
                Studentdto = x.Student == null ? null : new ReadStudentfotTEACH
                {
                    Name = x.Student.Name,
                    Email = x.Student.Email,
                    Phone = x.Student.Phone
                }
            }).ToList();

            return Ok(profile);
        }
        [HttpGet("ById")]
        public async Task<IActionResult> GetOnProfile(int id)
        {
            var pro = await _profile.GetProfille(id);

            if (pro == null)
                return NotFound();

            var Profile = new ReadOnProfile
            {
                Id = pro.Id,
                Name = pro.Name,
                Address = pro.Address,
                Type = pro.Type,
                Studentdto = pro.Student == null ? null : new ReadStudentfotTEACH
                {
                    Name = pro.Student.Name,
                    Email = pro.Student.Email,
                    Phone = pro.Student.Phone
                }
            };
            return Ok(Profile);
        }
        [HttpPut]
        public async Task<IActionResult> Update(int id, PutProfile dto)
        {
            var p = await _profile.GetById(id);
            if (p == null)
                return NotFound();
            p.Address = dto.Address;
            p.Type = dto.Type;

            await _profile.SavaChange();
            return Ok(new
            {
                p.Type,
                p.Address
            });
        }
        [HttpDelete]
        public async Task <IActionResult> Delete(int id )
        {
            var pid = await _profile.GetById(id);
            if (pid == null)
                return NotFound();
            await _profile.Delete(pid);
            await _profile.SavaChange();
            return NoContent();
        }
    }
}
