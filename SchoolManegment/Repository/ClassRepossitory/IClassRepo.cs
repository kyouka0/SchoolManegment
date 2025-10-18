using SchoolManegment.Models;
using SchoolManegment.Repository.GenericRepository;

namespace SchoolManegment.Repository.ClassRepossitory
{
    public interface IClassRepo :IGenericRepo<Classs>
    {
        Task<IEnumerable<Classs>> GetAllClass();
    }
}
