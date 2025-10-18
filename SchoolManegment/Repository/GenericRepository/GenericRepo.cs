
using Microsoft.EntityFrameworkCore;
using SchoolManegment.DB;

namespace SchoolManegment.Repository.GenericRepository
{
    public class GenericRepo<T> : IGenericRepo<T> where T : class
    {
        protected readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;
        public GenericRepo(AppDbContext appDbContext)
        {
            _context = appDbContext;
            _dbSet = appDbContext.Set<T>();
        }

        public async Task Add(T en)
        {
            await _dbSet.AddAsync(en);
        }
        
        public async Task Delete(T en)
        {
            _dbSet.Remove(en);
        }

        public async Task<IEnumerable<T>> Get()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<T> GetById(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task SavaChange()
        {
            await _context.SaveChangesAsync();
        }

        public async Task Update(T en)
        {
           _dbSet.Update(en);
        }
    }
}
