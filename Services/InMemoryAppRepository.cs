using Microsoft.AspNetCore.Identity;
using SimpleAuthMvc.Models;

namespace SimpleAuthMvc;

public class InMemoryAppRepository : IAppRepository
{
    public const string DemoAdminEmail = "admin@example.local";
    public const string DemoAdminPassword = "Admin123!";

    private readonly object _lock = new();
    private readonly List<AppUser> _users = [];
    private readonly List<UserNote> _notes = [];
    private int _nextUserId = 1;
    private int _nextNoteId = 1;

    public InMemoryAppRepository()
    {
        var passwordHasher = new PasswordHasher<AppUser>();
        var admin = new AppUser
        {
            Id = _nextUserId++,
            Email = DemoAdminEmail,
            PasswordHash = string.Empty,
            Role = "Admin",
            CreatedAt = DateTime.UtcNow
        };

        admin.PasswordHash = passwordHasher.HashPassword(admin, DemoAdminPassword);
        _users.Add(admin);
    }

    public Task<AppUser?> FindUserByEmailAsync(string email)
    {
        lock (_lock)
        {
            return Task.FromResult(_users.FirstOrDefault(user =>
                string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase)));
        }
    }

    public Task<AppUser?> FindUserByIdAsync(int id)
    {
        lock (_lock)
        {
            return Task.FromResult(_users.FirstOrDefault(user => user.Id == id));
        }
    }

    public Task<AppUser> CreateUserAsync(string email, string passwordHash, string role)
    {
        lock (_lock)
        {
            var user = new AppUser
            {
                Id = _nextUserId++,
                Email = email.Trim(),
                PasswordHash = passwordHash,
                Role = role,
                CreatedAt = DateTime.UtcNow
            };

            _users.Add(user);
            return Task.FromResult(user);
        }
    }

    public Task<IReadOnlyList<AppUser>> GetUsersAsync()
    {
        lock (_lock)
        {
            return Task.FromResult<IReadOnlyList<AppUser>>(_users
                .OrderBy(user => user.Id)
                .ToList());
        }
    }

    public Task<IReadOnlyList<UserNote>> GetNotesForUserAsync(int appUserId)
    {
        lock (_lock)
        {
            return Task.FromResult<IReadOnlyList<UserNote>>(_notes
                .Where(note => note.AppUserId == appUserId)
                .OrderByDescending(note => note.CreatedAt)
                .ToList());
        }
    }

    public Task<UserNote> AddNoteAsync(int appUserId, string title, string content)
    {
        lock (_lock)
        {
            var note = new UserNote
            {
                Id = _nextNoteId++,
                AppUserId = appUserId,
                Title = title.Trim(),
                Content = content.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            _notes.Add(note);
            return Task.FromResult(note);
        }
    }
}
