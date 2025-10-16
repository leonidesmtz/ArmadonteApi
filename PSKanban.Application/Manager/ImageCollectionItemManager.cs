using PSKanban.Manager;
using PSKanban.Application.Manager.IManager;
using PSKanban.Domain.Entities;
using PSKanban.Domain.Repositories;
using PSKanban.Domain.ViewModels;

namespace PSKanban.Application.Manager
{
    /// <summary>
    /// It is ImageCollectionItem for consulting, adding, updating and deleting the data of the ImageCollectionItem entity.
    /// </summary>
    /// <param name="viewModel">The view model.</param>
    /// <returns></returns>
    public class ImageCollectionItemManager : BaseManager<ImageCollectionItemViewModel, ImageCollectionItem>, IImageCollectionItemManager
    {
        private readonly IImageCollectionItemRepository _ImageCollectionItemRepository;

        public ImageCollectionItemManager(IImageCollectionItemRepository repository) : base(repository)
        {
            _ImageCollectionItemRepository = repository;
        }

        /// <summary>
        /// Adds ImageCollectionItem.
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns></returns>
        public override ImageCollectionItem AddConverter(ImageCollectionItemViewModel viewModel)
        {
            return new ImageCollectionItem()
            {
                CollectionItemId = viewModel.CollectionItemId,
                CollectionId = viewModel.CollectionId,
                ImageItemUrl = viewModel.ImageItemUrl,
            };
        }

        /// <summary>
        /// consult ImageCollectionItem
        /// </summary>
        /// <param name="entities">The entities.</param>
        /// <returns>
        /// records of ImageCollectionItem
        /// </returns>
        public override List<ImageCollectionItemViewModel> CollectionConverter(List<ImageCollectionItem> entities)
        {
            return entities.Select(e => new ImageCollectionItemViewModel
            {

                CollectionItemId = e.CollectionItemId,
                CollectionId = e.CollectionId ?? string.Empty,
                ImageItemUrl = e.ImageItemUrl ?? string.Empty,

            }).ToList();
        }

        /// <summary>
        /// consult StatusCatalog
        /// </summary>
        /// <param name="entity">The entities.</param>
        /// <returns>
        /// 1 record of StatusCatalog
        /// </returns>
        public override ImageCollectionItemViewModel SingleConverter(ImageCollectionItem entity)
        {
            return new ImageCollectionItemViewModel()
            {
                CollectionItemId = entity.CollectionItemId,
                CollectionId = entity.CollectionId ?? string.Empty,
                ImageItemUrl = entity.ImageItemUrl,
            };
        }

        /// <summary>
        /// Updates StatusCatalog
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <param name="entity">The entity.</param>
        /// <returns></returns>
        public override ImageCollectionItem UpdatedConverter(ImageCollectionItemViewModel viewModel, ImageCollectionItem entity)
        {
            entity.CollectionItemId = viewModel.CollectionItemId;
            entity.CollectionId = viewModel.CollectionId;
            entity.ImageItemUrl = viewModel.ImageItemUrl;

            return entity;
        }

        public List<ImageCollectionItemViewModel> GetItemsForCollectionWithRandomFill(string collectionId)
        {
            //Traer todos los items de la colección
            var collectionItems = _ImageCollectionItemRepository.GetAll()
                                    .Where(x => x.CollectionId == collectionId)
                                    .ToList();

            //Si hay menos de 8, traer otros items aleatorios
            int needed = 8 - collectionItems.Count;
            List<ImageCollectionItem> randomItems = new List<ImageCollectionItem>();

            if (needed > 0)
            {
                randomItems = _ImageCollectionItemRepository.GetAll()
                                    .Where(x => x.CollectionId != collectionId) // evitar duplicados
                                    .OrderBy(x => Guid.NewGuid())
                                    .Take(needed)
                                    .ToList();
            }

            //Combinar y mezclar
            var finalList = collectionItems.Concat(randomItems)
                                .OrderBy(x => Guid.NewGuid()) // mezcla aleatoriamente
                                .ToList();

            //Convertir a ViewModel
            return finalList.Select(x => SingleConverter(x)).ToList();
        }
    }
}
