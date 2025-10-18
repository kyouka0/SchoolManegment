using Microsoft.EntityFrameworkCore;
using SchoolManegment.DB;
using SchoolManegment.Models;
using SchoolManegment.Repository.GenericRepository;

namespace SchoolManegment.Repository.ClassRepossitory
{
    public class ClassRepo : GenericRepo<Classs>, IClassRepo
    {
        public ClassRepo(AppDbContext appDbContext) : base(appDbContext)
        {
        }

        public async Task<IEnumerable<Classs>> GetAllClass()
        {
            var e = await _context.classses.Include(x => x.students).Include(x => x.teacher).ToListAsync();
            return e;
        }
    }
}
