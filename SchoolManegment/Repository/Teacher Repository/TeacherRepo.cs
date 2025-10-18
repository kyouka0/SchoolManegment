using Microsoft.EntityFrameworkCore;
using SchoolManegment.DB;
using SchoolManegment.Models;
using SchoolManegment.Repository.GenericRepository;

namespace SchoolManegment.Repository.Teacher_Repository
{
    public class TeacherRepo : GenericRepo<Teacher>, ITeacher
    {
        public TeacherRepo(AppDbContext appDbContext) : base(appDbContext)
        {
        }

        public async Task<IEnumerable<Teacher>> GetTeachersAsync()
        {
            return await _context.teachers.Include(x => x.Classses).ThenInclude(x => x.students).Where(x => x.Classses.Count() > 1).ToListAsync();
        }

        public async Task<bool> IsActive(int id)
        {
        return await _context.classses.AnyAsync(x => x.TeacherId == id);
          
        }
    }
}
