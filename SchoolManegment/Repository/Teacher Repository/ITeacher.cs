using SchoolManegment.Models;
using SchoolManegment.Repository.GenericRepository;

namespace SchoolManegment.Repository.Teacher_Repository
{
    public interface ITeacher :IGenericRepo<Teacher>
    {
        Task<IEnumerable<Teacher>> GetTeachersAsync();
        Task<bool> IsActive(int id);
    }
}
