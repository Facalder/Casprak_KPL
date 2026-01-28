using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Test_Buku_API.Models;
using Test_Buku_API.Services;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Test_Buku_API.Controllers
{
    [ApiController]
    [Route("api/books")]
    public class BookController : Controller
    {
        private readonly BookService _service = new();

        // GET: /<controller>/
        [HttpGet]
        public IActionResult getAll()
        {
            var book = _service.getAllBooks();
            return Ok(book);
        }

        [HttpGet("{id}")]
        public IActionResult getById(Guid id)
        {
            var book = _service.getBookById(id);
            return Ok(book);
        }

        [HttpPost]
        public IActionResult create([FromBody] CreateBookDTO createBookDTO)
        {
            _service.createBook(createBookDTO);
            return Ok("Buku berhasil dibuat");
        }

        [HttpPut("{id}")]
        public IActionResult update(Guid bookId, [FromBody] UpdateBookDTO updateBookDTO)
        {
            _service.updateBook(bookId, updateBookDTO);
            return Ok("Buku berhasil di update");
        }

        [HttpDelete("{id}")]
        public IActionResult delete(Guid bookId)
        {
            _service.deleteBook(bookId);
            return Ok("Buku berhasil di delete");
        }
    }
}

