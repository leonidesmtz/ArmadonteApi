using PSKanban.Domain.Entities;
using PSKanban.Domain.ViewModels;
using PSKanban.Manager.IManager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PSKanban.Application.Manager.IManager
{
    public interface IImageCollectionItemManager : IBaseManager<ImageCollectionItemViewModel, ImageCollectionItem>
    {
        /// <summary>
        /// Devuelve hasta 8 items de una colección, completando con otros aleatorios si hacen falta
        /// </summary>
        List<ImageCollectionItemViewModel> GetItemsForCollectionWithRandomFill(string collectionId);
    }
}
