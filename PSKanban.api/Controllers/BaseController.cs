using Microsoft.AspNetCore.Mvc;
using PSKanban.Helpers;
using PSKanban.Manager.IManager;
using PSKanban.Utils;

namespace PSKanban.Controllers
{
    /// <summary>
    /// Base controller with CRUD operations
    /// </summary>
    /// <typeparam name="VM"></typeparam>
    /// <typeparam name="E"></typeparam>
    /// <typeparam name="F"></typeparam>
    public class BaseController<VM, E, F> : Controller where VM : class where E : class where F : class
    {
        private readonly IBaseManager<VM, E> _manager;

        public BaseController(IBaseManager<VM, E> manager)
        {
            _manager = manager;
        }

        /// <summary>
        /// Add new item
        /// </summary>
        /// <param name="viewModel"></param>
        /// <returns></returns>
        [HttpPost]
        public virtual IActionResult Add(VM viewModel)
        {
            var result = new JsonMessageResult();

            try
            {
                _manager.Add(viewModel);

                result.Success = 1;
                result.Detail = new { Message = "El registro se creó exitosamente!" };
            }
            catch (Exception ex)
            {
                result.Success = 0;
                result.Detail = new { Error = ex.Message };
            }
            return Json(result);
        }

        /// <summary>
        /// Delete single item
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete]
        public virtual IActionResult Delete(int id)
        {
            var result = new JsonMessageResult();

            try
            {
                _manager.Delete(id);

                result.Success = 1;
                result.Detail = new { Message = "El registro fue eliminado!" };
            }
            catch (Exception ex)
            {
                result.Success = 0;
                result.Detail = new { Error = ex.Message };
            }
            return Json(result);
        }

        /// <summary>
        /// Get a list of items
        /// We could apply pagination
        /// </summary>
        /// <param name="pagingParameter"></param>
        /// <param name="entityFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public virtual IActionResult GetAll(QueryParameter pagingParameter, F entityFilter)
        {
            var result = new JsonMessageResult();

            try
            {
                result.Success = 1;
                result.Detail = new { Models = _manager.GetAll(pagingParameter, (Filters.IFilter)entityFilter) };
            }
            catch (Exception ex)
            {
                result.Success = 0;
                result.Detail = new { Error = ex.Message.ToString() };
            }

            return Json(_manager.GetAll(pagingParameter, (Filters.IFilter)entityFilter));
        }

        /// <summary>
        /// Get single item by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public virtual IActionResult GetById(int id)
        {
            var result = new JsonMessageResult();

            try
            {
                result.Success = 1;
                result.Detail = new { Model = _manager.GetById(id) };
            }
            catch (Exception ex)
            {
                result.Success = 0;
                result.Detail = new { Error = ex.Message };
            }
            return Json(result);
        }

        /// <summary>
        /// Update item record
        /// </summary>
        /// <param name="id"></param>
        /// <param name="viewModel"></param>
        /// <returns></returns>
        [HttpPatch]
        public virtual IActionResult Update(int id, VM viewModel)
        {
            var result = new JsonMessageResult();

            try
            {
                _manager.Update(id, viewModel);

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
