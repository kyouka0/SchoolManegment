using SchoolManegment.Models;
using SchoolManegment.Repository.GenericRepository;

namespace SchoolManegment.Repository.SubjectRepository
{
    public interface ISubject : IGenericRepo<Subject>
    {
        Task <IEnumerable<Subject>> GetSubjectsAsync ();
    }
}
