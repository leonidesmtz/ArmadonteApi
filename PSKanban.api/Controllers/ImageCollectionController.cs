using Microsoft.AspNetCore.Mvc;
using PSKanban.Application.Filters;
using PSKanban.Application.Manager.IManager;
using PSKanban.Domain.Entities;
using PSKanban.Domain.ViewModels;
using PSKanban.Utils;

namespace PSKanban.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]
    public class ImageCollectionController : BaseController<ImageCollectionViewModel, ImageCollection, ImageCollectionFilter>
    {
        IImageCollectionManager _manager;
        public ImageCollectionController(IImageCollectionManager manager) : base(manager)
        {
            _manager = manager;
        }

        /// <summary>
        /// Adds ImageCollection
        /// </summary>
        /// <param name="state">The state.</param>
        /// <returns></returns>
        [HttpPost]
        public override IActionResult Add([FromBody] ImageCollectionViewModel state) => base.Add(state);

        /// <summary>
        /// consult ImageCollection
        /// </summary>
        /// <param name="pagingParameter"></param>
        /// <param name="entityFilter"></param>
        /// <returns>
        /// records of ImageCollection
        /// </returns>
        [HttpGet]
        public override IActionResult GetAll([FromQuery] QueryParameter pagingParameter, [FromQuery] ImageCollectionFilter entityFilter)
        {
            return base.GetAll(pagingParameter, entityFilter);
        }

        /// <summary>
        /// consult 1 ImageCollection
        /// </summary>
        /// <param name="id"></param>
        /// <returns>
        /// 1 record of ImageCollection
        /// </returns>
        [HttpGet("{id}")]
        public override IActionResult GetById(int id) => base.GetById(id);

        /// <summary>
        /// Endpoint que devuelve 1 ImageCollection aleatoria
        /// </summary>
        [HttpGet("Random")]
        public IActionResult GetRandom()
        {
            var result = _manager.GetRandom(); // Llama al método del Manager
            if (result == null)
                return NotFound();

            return Ok(result);
        }

    }
}
