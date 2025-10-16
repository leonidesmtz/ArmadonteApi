using PSKanban.Domain.Entities;
using PSKanban.Domain.ViewModels;
using PSKanban.Manager.IManager;

namespace PSKanban.Application.Manager.IManager
{
    public interface IImageCollectionManager : IBaseManager<ImageCollectionViewModel, ImageCollection>
    {
        ImageCollectionViewModel GetRandom();
    }
}