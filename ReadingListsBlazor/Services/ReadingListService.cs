using Microsoft.EntityFrameworkCore;
using ReadingListsBlazor.Data;
using ReadingListsBlazor.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ReadingListsBlazor.Services;

public class ReadingListService(BookTrackerDbContext context) : IReadingListService
{
    public async Task AddBookToListAsync(int bookId, int readingListId, ReadingStatus status)
    {
        var readingListBook = new ReadingListBook
        {
            BookId = bookId,
            ReadingListId = readingListId,
            Status = status,
            AddedDate = DateTime.UtcNow
        };

        context.ReadingListBooks.Add(readingListBook);
        await context.SaveChangesAsync();
    }

    public async Task UpdateBookStatusAsync(int readingListBookId, ReadingStatus newStatus)
    {
        var readingListBook = await context.ReadingListBooks.FindAsync(readingListBookId);
        if (readingListBook != null)
        {
            readingListBook.Status = newStatus;
            await context.SaveChangesAsync();
        }
    }

    public async Task<ReadingList> CreateReadingListAsync(string name)
    {
        var readingList = new ReadingList
        {
            Name = name,
            CreatedDate = DateTime.UtcNow
        };

        context.ReadingLists.Add(readingList);
        await context.SaveChangesAsync();
        return readingList;
    }

    public async Task<List<ReadingList>> GetAllReadingListsAsync()
    {
        return await context.ReadingLists
            .Include(rl => rl.ReadingListBooks)
                .ThenInclude(rlb => rlb.Book)
            .ToListAsync();
    }
}