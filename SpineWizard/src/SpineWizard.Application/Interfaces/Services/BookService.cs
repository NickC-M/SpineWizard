
using SpineWizard.Application.DTOs.Books;
using SpineWizard.Application.Interfaces.Services;
using SpineWizard.Core.Entities;
using SpineWizard.Core.Interfaces.Repositories;

namespace SpineWizard.Application.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;

    public BookService(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public async Task<IEnumerable<BookDto>> GetAllBooksAsync()
    {
        var books = await _bookRepository.GetAllAsync();

        return books.Select(MapToDto);
    }

    public async Task<BookDto?> GetBookByIdAsync(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);

        return book is null ? null : MapToDto(book);
    }

    public async Task<BookDto?> CreateBookAsync(CreateBookDto bookDto)
    {

        //check whether the ISBN already exists
        var isbnExists = await _bookRepository
            .ISBNExistsAsync(bookDto.ISBN);

        if (isbnExists)
        {
            return null;
        }

        var book = new Book
        {
            Title = bookDto.Title,
            Author = bookDto.Author,
            ISBN = bookDto.ISBN,
            Description = bookDto.Description,
            Price = bookDto.Price,
            StockQuantity = bookDto.StockQuantity,
            PublishedDate = bookDto.PublishedDate!.Value
        };

        var createdBook = await _bookRepository.AddAsync(book);

        return MapToDto(createdBook);
    }

    public async Task<BookDto?> UpdateBookAsync(
        int id,
        UpdateBookDto bookDto)
    {
        var book = await _bookRepository.GetByIdAsync(id);

        if (book is null)
        {
            return null;
        }

        book.Title = bookDto.Title;
        book.Author = bookDto.Author;
        book.ISBN = bookDto.ISBN;
        book.Description = bookDto.Description;
        book.Price = bookDto.Price;
        book.StockQuantity = bookDto.StockQuantity;
        book.PublishedDate = bookDto.PublishedDate!.Value;

        await _bookRepository.UpdateAsync(book);

        return MapToDto(book);
    }

    public async Task<bool> DeleteBookAsync(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);

        if (book is null)
        {
            return false;
        }

        await _bookRepository.DeleteAsync(book);

        return true;
    }

    private static BookDto MapToDto(Book book)
    {
        return new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            ISBN = book.ISBN,
            Description = book.Description,
            Price = book.Price,
            StockQuantity = book.StockQuantity,
            PublishedDate = book.PublishedDate
        };
    }
}
