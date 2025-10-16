using PSKanban.Domain.Entities;
using PSKanban.data.Repositories;
using PSKanban.data.Context;
using PSKanban.Domain.Repositories;

namespace PSKanban.domain.Repositories
{
    public class GameSessionDetailsRepository : BaseRepository<GameSessionDetails>, IGameSessionDetailsRepository
    {
        public GameSessionDetailsRepository(KanbanDbContext context) : base(context) { }
    }
}
