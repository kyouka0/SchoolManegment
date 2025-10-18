using Microsoft.EntityFrameworkCore;
using SchoolManegment.DB;
using SchoolManegment.Models;
using SchoolManegment.Repository.GenericRepository;

namespace SchoolManegment.Repository.SubjectRepository
{
    public class SubjectRepo : GenericRepo<Subject>, ISubject
    {
        public SubjectRepo(AppDbContext appDbContext) : base(appDbContext)
        {
        }

        public async Task<IEnumerable<Subject>> GetSubjectsAsync()
        {
            return await _context.subjects.Include(x => x.students).ToListAsync();
        }
    }
}
