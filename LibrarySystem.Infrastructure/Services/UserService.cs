using LibrarySystem.Application.Interfaces;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Infrastructure.Data;

namespace LibrarySystem.Infrastructure.Services;

public class UserService : IUserService
{
    public ApplicationUser? Authenticate(string email, string password)
    {
        return MockDataStore.Users.FirstOrDefault(u => 
            u.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && 
            u.Password == password);
    }

    public ApplicationUser? GetUserById(int id)
    {
        return MockDataStore.Users.FirstOrDefault(u => u.Id == id);
    }

    public void UpdateUserProfile(int userId, string fullName, string? profilePictureUrl)
    {
        var user = MockDataStore.Users.FirstOrDefault(u => u.Id == userId);
        if (user != null)
        {
            user.FullName = fullName;
            if (!string.IsNullOrEmpty(profilePictureUrl))
                user.ProfilePictureUrl = profilePictureUrl;
        }
    }
}
