using ASPHomework3.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASPHomework3.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private static List<Book> books = new List<Book>
        {
            new Book { Id = 1, Title = "1984", Author = "George Orwell", Year = 1949 },
            new Book { Id = 2, Title = "Dune", Author = "Frank Herbert", Year = 1965 },
            new Book { Id = 3, Title = "Foundation", Author = "Isaac Asimov", Year = 1951 }
        };

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(books);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var book = books.FirstOrDefault(x => x.Id == id);

            if (book == null)
                return NotFound("Book not found");

            return Ok(book);
        }

        [HttpGet("search")]
        public IActionResult Search([FromQuery] string? title, [FromQuery] string? author)
        {
            if (string.IsNullOrWhiteSpace(title))
                return BadRequest("Parameter 'title' is required");

            var query = books.Where(b =>
                b.Title.Contains(title, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(author))
            {
                query = query.Where(b =>
                    b.Author.Contains(author, StringComparison.OrdinalIgnoreCase));
            }

            return Ok(query.ToList());
        }

        [HttpPost]
        public IActionResult Create([FromBody] Book book)
        {
            if (string.IsNullOrWhiteSpace(book.Title) ||
                string.IsNullOrWhiteSpace(book.Author) ||
                book.Year < 1800)
            {
                return BadRequest("Invalid book data");
            }

            book.Id = books.Count == 0 ? 1 : books.Max(x => x.Id) + 1;
            books.Add(book);

            return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] Book book)
        {
            var existing = books.FirstOrDefault(x => x.Id == id);

            if (existing == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(book.Title) ||
                string.IsNullOrWhiteSpace(book.Author) ||
                book.Year < 1800)
            {
                return BadRequest("Invalid book data");
            }

            existing.Title = book.Title;
            existing.Author = book.Author;
            existing.Year = book.Year;

            return Ok(existing);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var book = books.FirstOrDefault(x => x.Id == id);

            if (book == null)
                return NotFound();

            books.Remove(book);

            return NoContent();
        }
    }
}
