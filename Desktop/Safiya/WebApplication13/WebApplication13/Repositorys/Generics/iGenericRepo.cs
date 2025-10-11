namespace WebApplication13.Repositorys.Generics
{
    public interface iGenericRepo<T> where T : class
    {
        Task<IEnumerable<T>> GetAll();

     

        Task<T> GetById(int id);

        Task<T> Create(T entity);

        Task Update(T entity);

        Task Delete(T entity);

        Task SaveChanges();



    }
}
