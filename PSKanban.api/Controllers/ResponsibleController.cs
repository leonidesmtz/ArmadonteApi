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
    /// controller to make modifications to the Responsible entity 
    /// </summary>
    public class ResponsibleController : BaseController<ResponsibleViewModel, Responsible, ResponsibleFilter>
    {
        IResponsibleManager _manager;
        public ResponsibleController(IResponsibleManager manager) : base(manager)
        {
            _manager = manager;
        }

        /// <summary>
        /// consult Responsible
        /// </summary>
        /// <param name="pagingParameter"></param>
        /// <param name="entityFilter"></param>
        /// <returns>
        /// records of Responsible
        /// </returns>
        [HttpGet]
        public override IActionResult GetAll([FromQuery] QueryParameter pagingParameter, [FromQuery] ResponsibleFilter entityFilter)
        {
            return base.GetAll(pagingParameter, entityFilter);
        }

        /// <summary>
        /// consult 1 Responsible
        /// </summary>
        /// <param name="id"></param>
        /// <returns>
        /// 1 record of Responsible
        /// </returns>
        [HttpGet("{id}")]
        public override IActionResult GetById(int id) => base.GetById(id);
    }
}
