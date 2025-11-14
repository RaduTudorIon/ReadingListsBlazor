using ReadingListsBlazor.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ReadingListsBlazor.Services;

public interface IBookService
{
    Task<List<Book>> GetAllBooksAsync();
    Task<Book?> GetBookByIdAsync(int id);
    Task<List<ReadingListBook>> GetBooksByStatusAsync(ReadingStatus status);
}