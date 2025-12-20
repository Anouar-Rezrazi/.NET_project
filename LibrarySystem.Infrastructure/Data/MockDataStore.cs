using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Enums;

namespace LibrarySystem.Infrastructure.Data;

public static class MockDataStore
{
    public static List<ApplicationUser> Users { get; } = new()
    {
        new ApplicationUser
        {
            Id = 1,
            Email = "member@gmail.com",
            Password = "member123",
            FullName = "John Member",
            ProfilePictureUrl = "https://ui-avatars.com/api/?name=John+Member&background=6366f1&color=fff&size=128",
            CreatedAt = DateTime.UtcNow.AddMonths(-6)
        }
    };

    public static List<Book> Books { get; } = new()
    {
        new Book { Id = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", Genre = Genre.Fiction, Price = 12.99m, IsAvailable = true, CoverImageUrl = "https://picsum.photos/seed/book1/200/300", Description = "A classic American novel" },
        new Book { Id = 2, Title = "1984", Author = "George Orwell", Genre = Genre.ScienceFiction, Price = 14.99m, IsAvailable = true, CoverImageUrl = "https://picsum.photos/seed/book2/200/300", Description = "Dystopian social science fiction" },
        new Book { Id = 3, Title = "To Kill a Mockingbird", Author = "Harper Lee", Genre = Genre.Fiction, Price = 11.99m, IsAvailable = false, CoverImageUrl = "https://picsum.photos/seed/book3/200/300", Description = "A gripping story of justice" },
        new Book { Id = 4, Title = "The Hobbit", Author = "J.R.R. Tolkien", Genre = Genre.Fantasy, Price = 15.99m, IsAvailable = true, CoverImageUrl = "https://picsum.photos/seed/book4/200/300", Description = "An unexpected journey" },
        new Book { Id = 5, Title = "Murder on the Orient Express", Author = "Agatha Christie", Genre = Genre.Mystery, Price = 10.99m, IsAvailable = true, CoverImageUrl = "https://picsum.photos/seed/book5/200/300", Description = "A classic whodunit" },
        new Book { Id = 6, Title = "Pride and Prejudice", Author = "Jane Austen", Genre = Genre.Romance, Price = 9.99m, IsAvailable = true, CoverImageUrl = "https://picsum.photos/seed/book6/200/300", Description = "A timeless love story" },
        new Book { Id = 7, Title = "The Da Vinci Code", Author = "Dan Brown", Genre = Genre.Thriller, Price = 13.99m, IsAvailable = true, CoverImageUrl = "https://picsum.photos/seed/book7/200/300", Description = "A pulse-pounding thriller" },
        new Book { Id = 8, Title = "Steve Jobs", Author = "Walter Isaacson", Genre = Genre.Biography, Price = 18.99m, IsAvailable = true, CoverImageUrl = "https://picsum.photos/seed/book8/200/300", Description = "Biography of the Apple founder" },
        new Book { Id = 9, Title = "Sapiens", Author = "Yuval Noah Harari", Genre = Genre.History, Price = 16.99m, IsAvailable = false, CoverImageUrl = "https://picsum.photos/seed/book9/200/300", Description = "A brief history of humankind" },
        new Book { Id = 10, Title = "Atomic Habits", Author = "James Clear", Genre = Genre.SelfHelp, Price = 14.99m, IsAvailable = true, CoverImageUrl = "https://picsum.photos/seed/book10/200/300", Description = "Build good habits, break bad ones" },
        new Book { Id = 11, Title = "Harry Potter and the Sorcerer's Stone", Author = "J.K. Rowling", Genre = Genre.Fantasy, Price = 12.99m, IsAvailable = true, CoverImageUrl = "https://picsum.photos/seed/book11/200/300", Description = "The boy who lived" },
        new Book { Id = 12, Title = "Clean Code", Author = "Robert C. Martin", Genre = Genre.Technology, Price = 39.99m, IsAvailable = true, CoverImageUrl = "https://picsum.photos/seed/book12/200/300", Description = "A handbook of agile software craftsmanship" },
        new Book { Id = 13, Title = "The Shining", Author = "Stephen King", Genre = Genre.Thriller, Price = 11.99m, IsAvailable = true, CoverImageUrl = "https://picsum.photos/seed/book13/200/300", Description = "A spine-chilling horror classic" },
        new Book { Id = 14, Title = "Dune", Author = "Frank Herbert", Genre = Genre.ScienceFiction, Price = 17.99m, IsAvailable = true, CoverImageUrl = "https://picsum.photos/seed/book14/200/300", Description = "Epic science fiction adventure" },
        new Book { Id = 15, Title = "The Alchemist", Author = "Paulo Coelho", Genre = Genre.Fiction, Price = 10.99m, IsAvailable = true, CoverImageUrl = "https://picsum.photos/seed/book15/200/300", Description = "A fable about following your dreams" },
        new Book { Id = 16, Title = "Gone Girl", Author = "Gillian Flynn", Genre = Genre.Mystery, Price = 12.99m, IsAvailable = true, CoverImageUrl = "https://picsum.photos/seed/book16/200/300", Description = "A twisted psychological thriller" }
    };

    public static List<CartItem> CartItems { get; } = new();

    public static Dictionary<int, List<int>> UserBoughtBooks { get; } = new()
    {
        { 1, new List<int> { 1, 5, 12 } }
    };

    public static Dictionary<int, List<(int BookId, DateTime DueDate)>> UserLentBooks { get; } = new()
    {
        { 1, new List<(int, DateTime)> 
            { 
                (3, DateTime.Now.AddDays(7)), 
                (9, DateTime.Now.AddDays(14)),
                (4, DateTime.Now.AddDays(-2)) // Overdue
            } 
        }
    };
}
