using System;

namespace ReadingListsBlazor.Models;

public class ReadingListBook
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;
    public int ReadingListId { get; set; }
    public ReadingList ReadingList { get; set; } = null!;
    public ReadingStatus Status { get; set; }
    public DateTime AddedDate { get; set; }
}
