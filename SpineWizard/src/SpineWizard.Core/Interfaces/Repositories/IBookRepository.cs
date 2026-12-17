
using SpineWizard.Core.Entities;

namespace SpineWizard.Core.Interfaces.Repositories;

public interface IBookRepository
{
    Task<IEnumerable<Book>> GetAllAsync();

    Task<Book?> GetByIdAsync(int id);

    Task<Book> AddAsync(Book book);

    Task UpdateAsync(Book book);

    Task DeleteAsync(Book book);

    Task<bool> ExistsAsync(int id);
    //for duplicate book entries
    Task<bool> ISBNExistsAsync(string isbn);
}
