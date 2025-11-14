using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using ReadingListsBlazor.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection.Emit;

namespace ReadingListsBlazor.Data;


public class BookTrackerDbContext : DbContext
{
    public DbSet<Book> Books => Set<Book>();
    public DbSet<ReadingList> ReadingLists => Set<ReadingList>();
    public DbSet<ReadingListBook> ReadingListBooks => Set<ReadingListBook>();

    public BookTrackerDbContext(DbContextOptions<BookTrackerDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ReadingListBook>()
            .HasOne(rlb => rlb.Book)
            .WithMany(b => b.ReadingListBooks)
            .HasForeignKey(rlb => rlb.BookId);

        modelBuilder.Entity<ReadingListBook>()
            .HasOne(rlb => rlb.ReadingList)
            .WithMany(rl => rl.ReadingListBooks)
            .HasForeignKey(rlb => rlb.ReadingListId);

        // Seed initial data
        modelBuilder.Entity<Book>().HasData(
            new Book
            {
                Id = 1,
                Title = "The Great Gatsby",
                Author = "F. Scott Fitzgerald",
                Description = "A classic American novel set in the Jazz Age",
                PublishedDate = new DateTime(1925, 4, 10),
                CoverImage = GeneratePlaceholderImage("The Great Gatsby")
            },
            new Book
            {
                Id = 2,
                Title = "To Kill a Mockingbird",
                Author = "Harper Lee",
                Description = "A gripping tale of racial injustice and childhood innocence",
                PublishedDate = new DateTime(1960, 7, 11),
                CoverImage = GeneratePlaceholderImage("To Kill a Mockingbird")
            },
            new Book
            {
                Id = 3,
                Title = "1984",
                Author = "George Orwell",
                Description = "A dystopian social science fiction novel",
                PublishedDate = new DateTime(1949, 6, 8),
                CoverImage = GeneratePlaceholderImage("1984")
            },
            new Book
            {
                Id = 4,
                Title = "Pride and Prejudice",
                Author = "Jane Austen",
                Description = "A romantic novel of manners",
                PublishedDate = new DateTime(1813, 1, 28),
                CoverImage = GeneratePlaceholderImage("Pride and Prejudice")
            }
        );
    }

    private static byte[] GeneratePlaceholderImage(string bookTitle)
    {
        using var bitmap = new System.Drawing.Bitmap(200, 300);
        using var graphics = System.Drawing.Graphics.FromImage(bitmap);

        var random = new Random(bookTitle.GetHashCode());
        var color = System.Drawing.Color.FromArgb(
            random.Next(100, 200),
            random.Next(100, 200),
            random.Next(100, 200)
        );

        graphics.Clear(color);
        using var font = new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold);
        using var brush = new System.Drawing.SolidBrush(System.Drawing.Color.White);

        graphics.DrawString(bookTitle, font, brush, new System.Drawing.RectangleF(10, 130, 180, 40));

        using var stream = new MemoryStream();
        bitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
        return stream.ToArray();
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.ConfigureWarnings(warnings =>
               warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
    }
}