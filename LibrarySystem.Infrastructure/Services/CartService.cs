using LibrarySystem.Application.Interfaces;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Infrastructure.Data;

namespace LibrarySystem.Infrastructure.Services;

public class CartService : ICartService
{
    public IEnumerable<Book> GetCartItems(int userId)
    {
        var cartBookIds = MockDataStore.CartItems
            .Where(c => c.UserId == userId)
            .Select(c => c.BookId)
            .ToList();

        return MockDataStore.Books.Where(b => cartBookIds.Contains(b.Id));
    }

    public void AddToCart(int userId, int bookId)
    {
        if (!MockDataStore.CartItems.Any(c => c.UserId == userId && c.BookId == bookId))
        {
            MockDataStore.CartItems.Add(new CartItem
            {
                Id = MockDataStore.CartItems.Count + 1,
                UserId = userId,
                BookId = bookId,
                AddedAt = DateTime.UtcNow
            });
        }
    }

    public void RemoveFromCart(int userId, int bookId)
    {
        var item = MockDataStore.CartItems.FirstOrDefault(c => c.UserId == userId && c.BookId == bookId);
        if (item != null)
            MockDataStore.CartItems.Remove(item);
    }

    public void ClearCart(int userId)
    {
        MockDataStore.CartItems.RemoveAll(c => c.UserId == userId);
    }

    public int GetCartCount(int userId)
    {
        return MockDataStore.CartItems.Count(c => c.UserId == userId);
    }
}
