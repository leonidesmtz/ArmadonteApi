using PSKanban.Manager;
using PSKanban.Application.Manager.IManager;
using PSKanban.Domain.Entities;
using PSKanban.Domain.ViewModels;
using PSKanban.Domain.Repositories;

namespace PSKanban.Application.Manager
{
    public class ImageCollectionManager : BaseManager<ImageCollectionViewModel, ImageCollection>, IImageCollectionManager
    {
        private readonly IImageCollectionRepository _ImageCollectionRepository;

        public ImageCollectionManager(IImageCollectionRepository repository) : base(repository)
        {
            _ImageCollectionRepository = repository;
        }

        public override ImageCollection AddConverter(ImageCollectionViewModel viewModel)
        {
            return new ImageCollection()
            {
                CollectionId = viewModel.CollectionId,
                ImageUrl = viewModel.ImageUrl,
            };
        }

        public override List<ImageCollectionViewModel> CollectionConverter(List<ImageCollection> entities)
        {
            return entities.Select(e => new ImageCollectionViewModel
            {
                CollectionId = e.CollectionId,
                ImageUrl = e.ImageUrl ?? string.Empty,

            }).ToList();
        }

        public override ImageCollectionViewModel SingleConverter(ImageCollection entity)
        {
            return new ImageCollectionViewModel()
            {
                CollectionId = entity.CollectionId,
                ImageUrl = entity.ImageUrl ?? string.Empty,
            };
        }

        public override ImageCollection UpdatedConverter(ImageCollectionViewModel viewModel, ImageCollection entity)
        {
            entity.CollectionId = viewModel.CollectionId;
            entity.ImageUrl = viewModel.ImageUrl;

            return entity;
        }

        /// <summary>
        /// Devuelve 1 ImageCollection aleatoria
        /// </summary>
        public ImageCollectionViewModel GetRandom()
        {
            // Usando OrderBy(Guid.NewGuid()) para obtener 1 registro aleatorio
            var entity = _ImageCollectionRepository.GetAll() // IQueryable<ImageCollection>
                                .OrderBy(x => Guid.NewGuid())
                                .FirstOrDefault();

            if (entity == null) return null;

            return SingleConverter(entity); // Convierte a ViewModel
        }
    }
}
