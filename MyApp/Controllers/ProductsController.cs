using Microsoft.AspNetCore.Mvc;
using MyApp.Business.Interfaces;
using MyApp.Models.DTOs;

namespace MyApp.Api.Controllers
{
    [ApiController] 
    [Route("api/[controller]")] 
    public class ProductsController : ControllerBase
    {
        public readonly IProductService _services;
        public ProductsController(IProductService services)
        {
            _services = services;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _services.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _services.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> Create(ProductCreateDto dto)
        {
            var result = await _services.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ProductUpdateDto dto)
        {
            var updated = await _services.UpdateAsync(id, dto);
            if (!updated) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _services.DeleteAsync(id);
            if (!deleted) return NotFound(); 
            return NoContent();
        }
    }
}
