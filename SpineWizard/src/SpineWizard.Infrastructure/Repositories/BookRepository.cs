
using Microsoft.EntityFrameworkCore;
using SpineWizard.Core.Entities;
using SpineWizard.Core.Interfaces.Repositories;
using SpineWizard.Infrastructure.Data;

namespace SpineWizard.Infrastructure.Repositories;

public class BookRepository : IBookRepository
{
    private readonly ApplicationDbContext _context;

    public BookRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Book>> GetAllAsync()
    {
        return await _context.Books
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Book?> GetByIdAsync(int id)
    {
        return await _context.Books
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<Book> AddAsync(Book book)
    {
        await _context.Books.AddAsync(book);
        await _context.SaveChangesAsync();

        return book;
    }

    public async Task UpdateAsync(Book book)
    {
        _context.Books.Update(book);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Book book)
    {
        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Books
            .AnyAsync(b => b.Id == id);
    }

    //for duplicate book entries
    public async Task<bool> ISBNExistsAsync(string isbn)
    {
        return await _context.Books
            .AnyAsync(b => b.ISBN == isbn);
    }
}
