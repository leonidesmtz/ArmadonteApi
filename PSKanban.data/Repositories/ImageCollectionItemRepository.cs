using PSKanban.data.Context;
using PSKanban.data.Repositories;
using PSKanban.Domain.Entities;
using PSKanban.Domain.Repositories;

namespace PSKanban.domain.Repositories
{
    public class ImageCollectionItemRepository : BaseRepository<ImageCollectionItem>, IImageCollectionItemRepository
    {
        public ImageCollectionItemRepository(KanbanDbContext context) : base(context) { }
    }
}
