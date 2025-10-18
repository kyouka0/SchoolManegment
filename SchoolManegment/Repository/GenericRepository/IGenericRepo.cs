namespace SchoolManegment.Repository.GenericRepository
{
    public interface IGenericRepo<T> where T : class
    {
        Task<IEnumerable<T>> Get();
        Task Add(T en);
        Task<T> GetById(int id);
        Task Update(T en);
        Task Delete(T en);
        Task SavaChange();

    }
}
