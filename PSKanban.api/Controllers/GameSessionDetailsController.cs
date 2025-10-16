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
    /// controller to make modifications to the GameSessionDetails entity 
    /// </summary>
    public class GameSessionDetailsController : BaseController<GameSessionDetailsViewModel, GameSessionDetails, GameSessionDetailsFilter>
    {
        IGameSessionDetailsManager _manager;
        public GameSessionDetailsController(IGameSessionDetailsManager manager) : base(manager)
        {
            _manager = manager;
        }

        /// <summary>
        /// Adds Activitie
        /// </summary>
        /// <param name="state">The state.</param>
        /// <returns></returns>
        [HttpPost]
        public override IActionResult Add([FromBody] GameSessionDetailsViewModel state) => base.Add(state);

        /// <summary>
        /// consult GameSessionDetails
        /// </summary>
        /// <param name="pagingParameter"></param>
        /// <param name="entityFilter"></param>
        /// <returns>
        /// records of GameSessionDetails
        /// </returns>
        [HttpGet]
        public override IActionResult GetAll([FromQuery] QueryParameter pagingParameter, [FromQuery] GameSessionDetailsFilter entityFilter)
        {
            return base.GetAll(pagingParameter, entityFilter);
        }

        /// <summary>
        /// consult 1 GameSessionDetails
        /// </summary>
        /// <param name="id"></param>
        /// <returns>
        /// 1 record of GameSessionDetails
        /// </returns>
        [HttpGet("{id}")]
        public override IActionResult GetById(int id) => base.GetById(id);

        /// <summary>
        /// Updates a GameSessionDetails record
        /// </summary>
        /// <param name="id">The GameSessionId to update</param>
        /// <param name="viewModel">The updated data</param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public override IActionResult Update(int id, [FromBody] GameSessionDetailsViewModel viewModel)
        {
            return base.Update(id, viewModel);
        }
    }
}
