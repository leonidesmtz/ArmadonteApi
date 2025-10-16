using PSKanban.Manager;
using PSKanban.Application.Manager.IManager;
using PSKanban.Domain.Entities;
using PSKanban.Domain.Repositories;
using PSKanban.Domain.ViewModels;

namespace PSKanban.Application.Manager
{
    /// <summary>
    /// It is responsible for consulting, adding, updating and deleting the data of the Responsible entity.
    /// </summary>
    /// <param name="viewModel">The view model.</param>
    /// <returns></returns>
    public class ResponsibleManager : BaseManager<ResponsibleViewModel, Responsible>, IResponsibleManager
    {
        private readonly IResponsibleRepository _ResponsibleRepository;

        public ResponsibleManager(IResponsibleRepository repository) : base(repository)
        {
            _ResponsibleRepository = repository;
        }

        /// <summary>
        /// Adds Responsible.
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns></returns>
        public override Responsible AddConverter(ResponsibleViewModel viewModel)
        {
            return new Responsible()
            {
                ResponsibleId = viewModel.ResponsibleId,
                ResponsibleName = viewModel.ResponsibleName,
            };
        }

        /// <summary>
        /// consult Responsible
        /// </summary>
        /// <param name="entities">The entities.</param>
        /// <returns>
        /// records of Responsible
        /// </returns>
        public override List<ResponsibleViewModel> CollectionConverter(List<Responsible> entities)
        {
            return entities.Select(e => new ResponsibleViewModel
            {

                ResponsibleId = e.ResponsibleId,
                ResponsibleName = e.ResponsibleName ?? string.Empty,

            }).ToList();
        }

        /// <summary>
        /// consult Responsible
        /// </summary>
        /// <param name="entity">The entities.</param>
        /// <returns>
        /// 1 record of Responsible
        /// </returns>
        public override ResponsibleViewModel SingleConverter(Responsible entity)
        {
            return new ResponsibleViewModel()
            {
                ResponsibleId = entity.ResponsibleId,
                ResponsibleName = entity.ResponsibleName ?? string.Empty,
            };
        }

        /// <summary>
        /// Updates Responsible
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <param name="entity">The entity.</param>
        /// <returns></returns>
        public override Responsible UpdatedConverter(ResponsibleViewModel viewModel, Responsible entity)
        {
            entity.ResponsibleId = viewModel.ResponsibleId;
            entity.ResponsibleName = viewModel.ResponsibleName;

            return entity;
        }
    }
}