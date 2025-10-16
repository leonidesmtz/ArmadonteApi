using PSKanban.Domain.Entities;
using PSKanban.data.Repositories;
using PSKanban.data.Context;
using PSKanban.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using PSKanban.Domain.ViewModels;

namespace PSKanban.domain.Repositories
{
    public class ActivitieRepository : BaseRepository<Activitie>, IActivitieRepository
    {
        private readonly KanbanDbContext _context;
        public ActivitieRepository(KanbanDbContext context) : base(context) { 
            _context = context;
        }

        public IEnumerable<ActivitieDetailViewModel> GetActivitiesDetails()
        {
            return _context.Activities
                .Include(a => a.StatusCatalog)
                .Include(a => a.Responsible)
                .Select(a => new ActivitieDetailViewModel
                {
                    ActivityId = a.ActivityId,
                    ActivityName = a.ActivityName ?? string.Empty,
                    ActivityDescription = a.ActivityDescription ?? string.Empty,
                    StatusId = a.StatusId,
                    Description = a.StatusCatalog.Description,
                    EngagementDate = a.EngagementDate,
                    EstimatedHours = a.EstimatedHours,
                    ResponsibleId = a.ResponsibleId,
                    ResponsibleName = a.Responsible.ResponsibleName

                }).ToList();
        }
    }
}