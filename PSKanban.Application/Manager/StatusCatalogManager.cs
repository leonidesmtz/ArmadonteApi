using PSKanban.Manager;
using PSKanban.Application.Manager.IManager;
using PSKanban.Domain.Entities;
using PSKanban.Domain.Repositories;
using PSKanban.Domain.ViewModels;

namespace PSKanban.Application.Manager
{
    /// <summary>
    /// It is StatusCatalog for consulting, adding, updating and deleting the data of the StatusCatalog entity.
    /// </summary>
    /// <param name="viewModel">The view model.</param>
    /// <returns></returns>
    public class StatusCatalogManager : BaseManager<StatusCatalogViewModel, StatusCatalog>, IStatusCatalogManager
    {
        private readonly IStatusCatalogRepository _StatusCatalogRepository;

        public StatusCatalogManager(IStatusCatalogRepository repository) : base(repository)
        {
            _StatusCatalogRepository = repository;
        }

        /// <summary>
        /// Adds StatusCatalog.
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns></returns>
        public override StatusCatalog AddConverter(StatusCatalogViewModel viewModel)
        {
            return new StatusCatalog()
            {
                StatusId = viewModel.StatusId,
                Description = viewModel.Description,
            };
        }

        /// <summary>
        /// consult StatusCatalog
        /// </summary>
        /// <param name="entities">The entities.</param>
        /// <returns>
        /// records of StatusCatalog
        /// </returns>
        public override List<StatusCatalogViewModel> CollectionConverter(List<StatusCatalog> entities)
        {
            return entities.Select(e => new StatusCatalogViewModel
            {

                StatusId = e.StatusId,
                Description = e.Description ?? string.Empty,

            }).ToList();
        }

        /// <summary>
        /// consult StatusCatalog
        /// </summary>
        /// <param name="entity">The entities.</param>
        /// <returns>
        /// 1 record of StatusCatalog
        /// </returns>
        public override StatusCatalogViewModel SingleConverter(StatusCatalog entity)
        {
            return new StatusCatalogViewModel()
            {
                StatusId = entity.StatusId,
                Description = entity.Description ?? string.Empty,
            };
        }

        /// <summary>
        /// Updates StatusCatalog
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <param name="entity">The entity.</param>
        /// <returns></returns>
        public override StatusCatalog UpdatedConverter(StatusCatalogViewModel viewModel, StatusCatalog entity)
        {
            entity.StatusId = viewModel.StatusId;
            entity.Description = viewModel.Description;

            return entity;
        }
    }
}