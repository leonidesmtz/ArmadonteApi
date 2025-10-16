using Microsoft.AspNetCore.Mvc;
using PSKanban.Helpers;
using PSKanban.Utils;
using PSKanban.Application.Filters;
using PSKanban.Application.Manager.IManager;
using PSKanban.Domain.Entities;
using PSKanban.Domain.ViewModels;

namespace PSKanban.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]
    /// <summary>
    /// controller to make modifications to the StatusCatalog entity 
    /// </summary>
    public class StatusCatalogController : BaseController<StatusCatalogViewModel, StatusCatalog, StatusCatalogFilter>
    {
        IStatusCatalogManager _manager;
        public StatusCatalogController(IStatusCatalogManager manager) : base(manager)
        {
            _manager = manager;
        }

        /// <summary>
        /// consult StatusCatalog
        /// </summary>
        /// <param name="pagingParameter"></param>
        /// <param name="entityFilter"></param>
        /// <returns>
        /// records of StatusCatalog
        /// </returns>
        [HttpGet]
        public override IActionResult GetAll([FromQuery] QueryParameter pagingParameter, [FromQuery] StatusCatalogFilter entityFilter)
        {
            return base.GetAll(pagingParameter, entityFilter);
        }

        /// <summary>
        /// consult 1 StatusCatalog
        /// </summary>
        /// <param name="id"></param>
        /// <returns>
        /// 1 record of StatusCatalog
        /// </returns>
        [HttpGet("{id}")]
        public override IActionResult GetById(int id) => base.GetById(id);
    }
}
