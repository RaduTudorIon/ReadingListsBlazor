using System;
using System.Collections.Generic;

namespace ReadingListsBlazor.Models;

public class ReadingList
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public DateTime CreatedDate { get; set; }
    public ICollection<ReadingListBook> ReadingListBooks { get; set; } = [];
}