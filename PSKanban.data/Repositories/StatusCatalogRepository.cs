using PSKanban.Domain.Entities;
using PSKanban.data.Repositories;
using PSKanban.data.Context;
using PSKanban.Domain.Repositories;

namespace PSKanban.domain.Repositories
{
    public class StatusCatalogRepository : BaseRepository<StatusCatalog>, IStatusCatalogRepository
    {
        public StatusCatalogRepository(KanbanDbContext context) : base(context) { }
    }
}