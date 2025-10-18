using SchoolManegment.Models;
using SchoolManegment.Repository.GenericRepository;

namespace SchoolManegment.Repository.Student_Repository
{
    public interface IStudent : IGenericRepo<Student>
    {
        Task <IEnumerable<Student>> GetAll();
        Task<Student> DDetailsFotStudent(int id);

    }
}
