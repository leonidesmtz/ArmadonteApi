using PSKanban.Application.Manager.IManager;
using PSKanban.Domain.Entities;
using PSKanban.Domain.Repositories;
using PSKanban.Domain.ViewModels;
using PSKanban.Manager;

namespace PSKanban.Application.Manager
{
    /// <summary>
    /// It is responsible for consulting, adding, updating and deleting the data of the Activitie entity.
    /// </summary>
    /// <param name="viewModel">The view model.</param>
    /// <returns></returns>
    public class ActivitieManager : BaseManager<ActivitieViewModel, Activitie>, IActivitieManager
    {
        private readonly IActivitieRepository _ActivitieRepository;

        public ActivitieManager(IActivitieRepository repository) : base(repository)
        {
            _ActivitieRepository = repository;
        }

        /// <summary>
        /// Adds Activitie.
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns></returns>
        public override Activitie AddConverter(ActivitieViewModel viewModel)
        {
            return new Activitie()
            {
                ActivityName = viewModel.ActivityName,
                ActivityDescription = viewModel.ActivityDescription,
                StatusId = viewModel.StatusId,
                EngagementDate = DateTime.Now,
                EstimatedHours = viewModel.EstimatedHours,
                ResponsibleId = viewModel.ResponsibleId,
            };
        }

        /// <summary>
        /// consult Activitie
        /// </summary>
        /// <param name="entities">The entities.</param>
        /// <returns>
        /// records of Activitie
        /// </returns>
        public override List<ActivitieViewModel> CollectionConverter(List<Activitie> entities)
        {
            return entities.Select(e => new ActivitieViewModel
            {
                ActivityId = e.ActivityId,
                ActivityName = e.ActivityName ?? string.Empty,
                ActivityDescription = e.ActivityDescription ?? string.Empty,
                StatusId = e.StatusId,
                EngagementDate = e.EngagementDate ?? DateTime.MinValue,
                EstimatedHours = e.EstimatedHours,
                ResponsibleId = e.ResponsibleId,
            }).ToList();
        }

        /// <summary>
        /// consult Activitie
        /// </summary>
        /// <param name="entity">The entities.</param>
        /// <returns>
        /// 1 record of Activitie
        /// </returns>
        public override ActivitieViewModel SingleConverter(Activitie entity)
        {

            if (entity == null)
            {
                throw new KeyNotFoundException("No se encontró la actividad.");
            }

            return new ActivitieViewModel()
            {
                ActivityId = entity.ActivityId,
                ActivityName = entity.ActivityName ?? string.Empty,
                ActivityDescription = entity.ActivityDescription ?? string.Empty,
                StatusId = entity.StatusId,
                EngagementDate = DateTime.Now,
                EstimatedHours = entity.EstimatedHours,
                ResponsibleId = entity.ResponsibleId,
            };
        }

        /// <summary>
        /// Updates Activitie
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <param name="entity">The entity.</param>
        /// <returns></returns>
        public override Activitie UpdatedConverter(ActivitieViewModel viewModel, Activitie entity)
        {
            entity.ActivityId = viewModel.ActivityId;
            entity.ActivityName = viewModel.ActivityName;
            entity.ActivityDescription = viewModel.ActivityDescription;
            entity.StatusId = viewModel.StatusId;
            entity.EngagementDate = viewModel.EngagementDate;
            entity.EstimatedHours = viewModel.EstimatedHours;
            entity.ResponsibleId = viewModel.ResponsibleId;

            return entity;
        }

        /// <summary>
        /// Update Status technical inspection.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="dateOfReceipt">The date of receipt.</param>
        public void StatusActivitie(int id, int idStatus)
        {
            var entity = _ActivitieRepository.GetById(id);

            entity.StatusId = idStatus;

            _ActivitieRepository.Update(entity);
        }
    }
}