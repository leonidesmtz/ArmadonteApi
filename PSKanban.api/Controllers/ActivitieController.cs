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
    /// controller to make modifications to the Activitie entity 
    /// </summary>
    public class ActivitieController : BaseController<ActivitieViewModel, Activitie, ActivitieFilter>
    {
        IActivitieManager _manager;
        public ActivitieController(IActivitieManager manager) : base(manager) {
            _manager = manager;
        }

        /// <summary>
        /// Adds Activitie
        /// </summary>
        /// <param name="state">The state.</param>
        /// <returns></returns>
        [HttpPost]
        public override IActionResult Add([FromBody] ActivitieViewModel state) => base.Add(state);

        /// <summary>
        /// consult Activitie
        /// </summary>
        /// <param name="pagingParameter"></param>
        /// <param name="entityFilter"></param>
        /// <returns>
        /// records of Activitie
        /// </returns>
        [HttpGet]
        public override IActionResult GetAll([FromQuery] QueryParameter pagingParameter, [FromQuery] ActivitieFilter entityFilter)
        {
            return base.GetAll(pagingParameter, entityFilter);
        }

        /// <summary>
        /// consult 1 Activitie
        /// </summary>
        /// <param name="id"></param>
        /// <returns>
        /// 1 record of Activitie
        /// </returns>
        [HttpGet("{id}")]
        public override IActionResult GetById(int id) => base.GetById(id);

        /// <summary>
        /// Dates the of receipt.
        /// </summary>
        /// <param name="Id">The identifier.</param>
        /// <param name="Status">The date of receipt.</param>
        /// <returns></returns>
        [HttpPatch("{id}/status-activitie")]
        public IActionResult DateOfReceipt(int id, int idStatus)
        {
            var result = new JsonMessageResult();

            try
            {
                _manager.StatusActivitie(id, idStatus);
                result.Success = 1;
                result.Detail = new { Message = "El registro fue actualizado!" };
            }
            catch (Exception ex)
            {
                result.Success = 0;
                result.Detail = new { Error = ex.Message };
            }

            return Json(result);
        }
    }

}
