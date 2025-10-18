using SchoolManegment.Models;
using SchoolManegment.Repository.GenericRepository;

namespace SchoolManegment.Repository.ProfileRepository
{
    public interface IProfile : IGenericRepo<Profille>
    {
        Task<IEnumerable<Profille>> GetProfilles();
        Task<Profille> GetProfille(int id);
    }
}
