using Microsoft.AspNetCore.Mvc;
using RetoTecnicoPD.Models;
using RetoTecnicoPD.Services;

namespace RetoTecnicoPD.Controllers
{
    [ApiController]
    [Route("books")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _service;

        public BooksController(IBookService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            CreateBookRequest request)
        {
            var result = await _service.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Id },
                result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            string? author,
            BookStatus? status)
        {
            var result = await _service.GetAllAsync(
                author,
                status);

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var book = await _service.GetByIdAsync(id);

            if (book == null)
                return NotFound();

            return Ok(book);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch(
            Guid id,
            UpdateBookRequest request)
        {
            var updated =
                await _service.UpdateAsync(id, request);

            if (!updated)
                return NotFound();

            return NoContent();
        }
    }
}
