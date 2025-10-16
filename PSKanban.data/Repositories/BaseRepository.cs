using PSKanban.Utils;
using PSKanban.data.Context;
using PSKanban.Domain.Repositories;

namespace PSKanban.data.Repositories
{
    /// <summary>
    /// Base class with generic CRUD operations
    /// </summary>
    /// <typeparam name="E"></typeparam>
    public class BaseRepository<E> : IBaseRepository<E> where E : class
    {
        public KanbanDbContext _context;

        public BaseRepository(KanbanDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Single add method
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public E Add(E entity)
        {
            _context.Set<E>().Add(entity);
            _context.SaveChanges();

            return entity;
        }

        /// <summary>
        /// Range add method
        /// </summary>
        /// <param name="entities"></param>
        /// <returns></returns>
        public List<E> AddRange(List<E> entities)
        {
            _context.Set<E>().AddRange(entities);
            _context.SaveChanges();

            return entities;
        }

        /// <summary>
        /// Single delete method
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userId"></param>
        public void Delete(int id)
        {
            var entity = this.GetById(id);

            GenericObject.TrySetProperty(entity, "IsActive", false);

            _context.SaveChanges();
        }

        /// <summary>
        /// Get all records about one entity
        /// </summary>
        /// <returns></returns>
        public virtual IQueryable<E> GetAll()
        {
            return _context.Set<E>().AsQueryable();
        }

        /// <summary>
        /// Get record by Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public virtual E GetById(int id)
        {
            return _context.Set<E>().Find(id);
        }

        /// <summary>
        /// Update single record
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public void Update(E entity)
        {
            _context.Set<E>().Update(entity);
            _context.SaveChanges();
        }

        /// <summary>
        /// Range update method
        /// Necessary add implementation
        /// </summary>
        /// <param name="entities"></param>
        /// <exception cref="NotImplementedException"></exception>
        public virtual void UpdateRange(List<E> entities)
        {
            _context.Set<E>().UpdateRange(entities);
            _context.SaveChanges();
        }
    }
}