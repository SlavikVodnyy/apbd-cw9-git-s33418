using SimpleAuthMvc.Models;

namespace SimpleAuthMvc;

public interface IAppRepository
{
    Task<AppUser?> FindUserByEmailAsync(string email);
    Task<AppUser?> FindUserByIdAsync(int id);
    Task<AppUser> CreateUserAsync(string email, string passwordHash, string role);
    Task<IReadOnlyList<AppUser>> GetUsersAsync();
    Task<IReadOnlyList<UserNote>> GetNotesForUserAsync(int appUserId);
    Task<UserNote> AddNoteAsync(int appUserId, string title, string content);
}
