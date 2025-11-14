using System;
using System.Collections.Generic;

namespace ReadingListsBlazor.Models;

public class Book
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Author { get; set; }
    public string? Description { get; set; }
    public byte[]? CoverImage { get; set; }
    public DateTime PublishedDate { get; set; }
    public ICollection<ReadingListBook> ReadingListBooks { get; set; } = [];
}