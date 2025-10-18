using Microsoft.EntityFrameworkCore;
using SchoolManegment.DB;
using SchoolManegment.Models;
using SchoolManegment.Repository.GenericRepository;

namespace SchoolManegment.Repository.Student_Repository
{
    public class StudentRepo : GenericRepo<Student>, IStudent
    {
        public StudentRepo(AppDbContext appDbContext) : base(appDbContext)
        {
        }

        public async Task<Student> DDetailsFotStudent(int id)
        {

            var e = await _context.students.Include(x => x.classs).Include(z => z.Subjects).Include(z => z.Profille).FirstOrDefaultAsync();
            return e;

        }

        public async Task<IEnumerable<Student>> GetAll()
        {
            return await _context.students.Include(x => x.classs).Include(z => z.Subjects).Include(z => z.Profille).OrderByDescending(x => x.Profille.Type).ToListAsync();
        }

      
    }
}
