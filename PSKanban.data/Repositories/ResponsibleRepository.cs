using PSKanban.Domain.Entities;
using PSKanban.data.Repositories;
using PSKanban.data.Context;
using PSKanban.Domain.Repositories;

namespace PSKanban.domain.Repositories
{
    public class ResponsibleRepository : BaseRepository<Responsible>, IResponsibleRepository
    {
        public ResponsibleRepository(KanbanDbContext context) : base(context) { }
    }
}