using Microsoft.EntityFrameworkCore;
using SchoolManegment.DB;
using SchoolManegment.Models;
using SchoolManegment.Repository.GenericRepository;

namespace SchoolManegment.Repository.ProfileRepository
{
    public class ProfileRepo : GenericRepo<Profille>, IProfile
    {
        public ProfileRepo(AppDbContext appDbContext) : base(appDbContext)
        {
        }

        public async Task<Profille> GetProfille(int id)
        {
            var profille = await _context.profilles.Include(x => x.Student).FirstOrDefaultAsync(x=> x.Id==id);
            return profille;
        }

        public async Task<IEnumerable<Profille>> GetProfilles()
        {
            return await _context.profilles.Include(x => x.Student).ToListAsync();
        }
    }
}
