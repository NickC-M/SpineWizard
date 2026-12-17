
using SpineWizard.Application.DTOs.Books;

namespace SpineWizard.Application.Interfaces.Services;

public interface IBookService
{
    Task<IEnumerable<BookDto>> GetAllBooksAsync();

    Task<BookDto?> GetBookByIdAsync(int id);

    Task<BookDto?> CreateBookAsync(CreateBookDto bookDto);

    Task<BookDto?> UpdateBookAsync(int id, UpdateBookDto bookDto);

    Task<bool> DeleteBookAsync(int id);
}
