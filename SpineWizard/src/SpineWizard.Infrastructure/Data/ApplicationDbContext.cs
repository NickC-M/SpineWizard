using Microsoft.EntityFrameworkCore;
using SpineWizard.Core.Entities;

namespace SpineWizard.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();
}