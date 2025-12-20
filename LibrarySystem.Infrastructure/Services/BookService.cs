using LibrarySystem.Application.Interfaces;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Enums;
using LibrarySystem.Infrastructure.Data;

namespace LibrarySystem.Infrastructure.Services;

public class BookService : IBookService
{
    public IEnumerable<Book> GetAllBooks()
    {
        return MockDataStore.Books.ToList();
    }

    public IEnumerable<Book> GetBooksByGenres(IEnumerable<Genre> genres)
    {
        var genreList = genres.ToList();
        if (!genreList.Any())
            return GetAllBooks();
            
        return MockDataStore.Books.Where(b => genreList.Contains(b.Genre)).ToList();
    }

    public Book? GetBookById(int id)
    {
        return MockDataStore.Books.FirstOrDefault(b => b.Id == id);
    }

    public IEnumerable<Book> GetUserBoughtBooks(int userId)
    {
        if (!MockDataStore.UserBoughtBooks.TryGetValue(userId, out var boughtBookIds))
            return Enumerable.Empty<Book>();

        return MockDataStore.Books
            .Where(b => boughtBookIds.Contains(b.Id))
            .Select(b => new Book
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                Genre = b.Genre,
                Price = b.Price,
                IsAvailable = b.IsAvailable,
                CoverImageUrl = b.CoverImageUrl,
                Description = b.Description,
                IsBought = true
            });
    }

    public IEnumerable<Book> GetUserLentBooks(int userId)
    {
        if (!MockDataStore.UserLentBooks.TryGetValue(userId, out var lentBooks))
            return Enumerable.Empty<Book>();

        return lentBooks.Select(lb =>
        {
            var book = MockDataStore.Books.FirstOrDefault(b => b.Id == lb.BookId);
            if (book == null) return null;
            
            return new Book
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                Genre = book.Genre,
                Price = book.Price,
                IsAvailable = book.IsAvailable,
                CoverImageUrl = book.CoverImageUrl,
                Description = book.Description,
                IsLent = true,
                DueDate = lb.DueDate
            };
        }).Where(b => b != null).Cast<Book>();
    }

    public void MarkAsBought(int bookId, int userId)
    {
        if (!MockDataStore.UserBoughtBooks.ContainsKey(userId))
            MockDataStore.UserBoughtBooks[userId] = new List<int>();

        if (!MockDataStore.UserBoughtBooks[userId].Contains(bookId))
            MockDataStore.UserBoughtBooks[userId].Add(bookId);
    }

    public void MarkAsLent(int bookId, int userId, DateTime dueDate)
    {
        if (!MockDataStore.UserLentBooks.ContainsKey(userId))
            MockDataStore.UserLentBooks[userId] = new List<(int, DateTime)>();

        if (!MockDataStore.UserLentBooks[userId].Any(lb => lb.BookId == bookId))
            MockDataStore.UserLentBooks[userId].Add((bookId, dueDate));
    }
}
