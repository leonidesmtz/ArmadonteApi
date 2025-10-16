namespace PSKanban.Domain.Repositories
{
    /// <summary>
    /// Base interface with CRUD operations 
    /// </summary>
    /// <typeparam name="VM"></typeparam>
    /// <typeparam name="E"></typeparam>
    public interface IBaseRepository<E>
    {
        E Add(E entity);
        List<E> AddRange(List<E> entity);
        void Delete(int id);
        IQueryable<E> GetAll();
        E GetById(int id);
        void Update(E entity);
        void UpdateRange(List<E> entities);
    }
}

