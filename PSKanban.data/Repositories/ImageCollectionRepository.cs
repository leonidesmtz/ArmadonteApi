using PSKanban.data.Context;
using PSKanban.data.Repositories;
using PSKanban.Domain.Entities;
using PSKanban.Domain.Repositories;

namespace PSKanban.domain.Repositories
{
    public class ImageCollectionRepository : BaseRepository<ImageCollection>, IImageCollectionRepository
    {
        public ImageCollectionRepository(KanbanDbContext context) : base(context) { }
    }
}
