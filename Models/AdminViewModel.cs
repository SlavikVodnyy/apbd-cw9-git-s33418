namespace SimpleAuthMvc.Models;

public class AdminViewModel
{
    public IReadOnlyList<AppUser> Users { get; set; } = [];
}
