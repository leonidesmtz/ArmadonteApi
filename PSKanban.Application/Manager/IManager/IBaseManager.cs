using PSKanban.Utils;

namespace PSKanban.Manager.IManager
{
    /// <summary>
    /// Base interface with the logic of CRUD operations
    /// </summary>
    /// <typeparam name="VM"></typeparam>
    /// <typeparam name="E"></typeparam>
    public interface IBaseManager<VM, E> where VM : class where E : class
    {
        VM Add(VM state);

        void Delete(int id);

        Tuple<List<VM>, Utils.PagedResult<E>> GetAll(QueryParameter pagingParameter, Filters.IFilter filter);

        VM GetById(int id);

        void Update(int id, VM state);
    }
}