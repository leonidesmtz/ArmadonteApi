using Microsoft.EntityFrameworkCore;
using PSKanban.Domain.Entities;

namespace PSKanban.data.Context
{
    public class KanbanDbContext(DbContextOptions<KanbanDbContext> options) : DbContext(options)
    {
        internal DbSet<Activitie> Activities { get; set; }
        internal DbSet<Responsible> Responsibles { get; set; }
        internal DbSet<StatusCatalog> StatusCatalog { get; set; }
        internal DbSet<ImageCollection> ImageCollections { get; set; }
        internal DbSet<ImageCollectionItem> ImageCollectionItems { get; set; }
        internal DbSet<GameSessionDetails> GameSessionDetails { get; set; }
    }
}