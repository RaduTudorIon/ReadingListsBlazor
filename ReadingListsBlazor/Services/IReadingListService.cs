using ReadingListsBlazor.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ReadingListsBlazor.Services;

public interface IReadingListService
{
    Task AddBookToListAsync(int bookId, int readingListId, ReadingStatus status);
    Task UpdateBookStatusAsync(int readingListBookId, ReadingStatus newStatus);
    Task<ReadingList> CreateReadingListAsync(string name);
    Task<List<ReadingList>> GetAllReadingListsAsync();
}