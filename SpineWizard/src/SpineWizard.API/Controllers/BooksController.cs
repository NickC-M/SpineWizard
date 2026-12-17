
using Microsoft.AspNetCore.Mvc;
using SpineWizard.Application.DTOs.Books;
using SpineWizard.Application.Interfaces.Services;

namespace SpineWizard.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    // GET: api/books
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookDto>>> GetAllBooks()
    {
        var books = await _bookService.GetAllBooksAsync();

        return Ok(books);
    }

    // GET: api/books/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookDto>> GetBookById(int id)
    {
        var book = await _bookService.GetBookByIdAsync(id);

        if (book is null)
        {
            return NotFound();
        }

        return Ok(book);
    }

    // POST: api/books
    [HttpPost]
    public async Task<ActionResult<BookDto>> CreateBook(
        CreateBookDto bookDto)
    {
        var createdBook = await _bookService.CreateBookAsync(bookDto);


        if (createdBook is null)
        {
            return Conflict(new
            {
                message = "A book with this ISBN already exists."
            });
        }


        return CreatedAtAction(
            nameof(GetBookById),
            new { id = createdBook.Id },
            createdBook);
    }

    // PUT: api/books/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateBook(
        int id,
        UpdateBookDto bookDto)
    {
        var updatedBook = await _bookService.UpdateBookAsync(id, bookDto);

        if (updatedBook is null)
        {
            return NotFound();
        }

        return NoContent();
    }

    // DELETE: api/books/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        var deleted = await _bookService.DeleteBookAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
