using Microsoft.EntityFrameworkCore;
using ReadingListsBlazor.Data;
using ReadingListsBlazor.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ReadingListsBlazor.Services;


public class BookService(BookTrackerDbContext context) : IBookService
{
    public async Task<List<Book>> GetAllBooksAsync()
    {
        return await context.Books.ToListAsync();
    }

    public async Task<Book?> GetBookByIdAsync(int id)
    {
        return await context.Books.FindAsync(id);
    }

    public async Task<List<ReadingListBook>> GetBooksByStatusAsync(ReadingStatus status)
    {
        return await context.ReadingListBooks
            .Include(rlb => rlb.Book)
            .Where(rlb => rlb.Status == status)
            .ToListAsync();
    }
}
