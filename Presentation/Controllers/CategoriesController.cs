using Entities.Models;
using Microsoft.AspNetCore.Mvc;
using Services.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly IServiceManager _manager;
        public CategoriesController(IServiceManager manager)
        {
            _manager = manager;
        }
        [HttpGet]
        public IActionResult GetAllCategories()
        {
            try
            {
                var categories = _manager.CategoryService.GetAllCategories(false);
                return Ok(categories);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpGet("{id:int}")]
        public IActionResult GetOneCategory([FromRoute(Name = "id")] int id)
        {
            try
            {
                var category = _manager.CategoryService.GetOneCategory(id, false);
                if (category is null)
                    return NotFound();
                return Ok(category);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPost]
        public IActionResult AddOneCategory([FromBody] Category category)
        {
            try
            {
                if (category is null)
                    return BadRequest();
                _manager.CategoryService.AddOneCategory(category);

                return StatusCode(201, category);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("{id:int}")]
        public IActionResult UpdateOneCategory([FromRoute(Name = "id")] int id, [FromBody] Category category)
        {
            try
            {
                if (category is null)
                    return BadRequest();
                _manager.CategoryService.UpdateOneCategory(id, category, true);
                return NoContent();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
        [HttpDelete("{id:int}")]
        public IActionResult DeleteOneCategory([FromRoute(Name = "id")] int id)
        {
            try
            {
                _manager.CategoryService.DeleteOneCategory(id, false);
                return NoContent();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
