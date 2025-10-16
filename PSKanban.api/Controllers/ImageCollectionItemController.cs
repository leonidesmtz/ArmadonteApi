using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PSKanban.Application.Filters;
using PSKanban.Application.Manager.IManager;
using PSKanban.Domain.Entities;
using PSKanban.Domain.ViewModels;
using PSKanban.Utils;

namespace PSKanban.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]
    /// <summary>
    /// controller to make modifications to the ImageCollectionItem entity 
    /// </summary>
    public class ImageCollectionItemController : BaseController<ImageCollectionItemViewModel, ImageCollectionItem, ImageCollectionItemFilter>
    {
        IImageCollectionItemManager _manager;
        public ImageCollectionItemController(IImageCollectionItemManager manager) : base(manager)
        {
            _manager = manager;
        }

        /// <summary>
        /// consult ImageCollectionItem
        /// </summary>
        /// <param name="pagingParameter"></param>
        /// <param name="entityFilter"></param>
        /// <returns>
        /// records of ImageCollectionItem
        /// </returns>
        [HttpGet]
        public override IActionResult GetAll([FromQuery] QueryParameter pagingParameter, [FromQuery] ImageCollectionItemFilter entityFilter)
        {
            return base.GetAll(pagingParameter, entityFilter);
        }

        /// <summary>
        /// consult 1 ImageCollectionItem
        /// </summary>
        /// <param name="id"></param>
        /// <returns>
        /// 1 record of ImageCollectionItem
        /// </returns>
        [HttpGet("{id}")]
        public override IActionResult GetById(int id) => base.GetById(id);

        /// <summary>
        /// consult image random ImageCollectionItem
        /// </summary>
        /// <param name="id"></param>
        /// <returns>
        /// 1 record of ImageCollectionItem
        /// </returns>
        [HttpGet("CollectionItemWithRandom")]
        public IActionResult GetItemsForCollectionWithRandom([FromQuery] string collectionId)
        {
            var items = _manager.GetItemsForCollectionWithRandomFill(collectionId);
            if (items == null)
                return NotFound();

            return Ok(items);
        }
    }
}