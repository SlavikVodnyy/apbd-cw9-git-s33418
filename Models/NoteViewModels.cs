using System.ComponentModel.DataAnnotations;

namespace SimpleAuthMvc.Models;

public class DashboardViewModel
{
    public IReadOnlyList<UserNote> Notes { get; set; } = [];
    public CreateNoteViewModel NewNote { get; set; } = new();
}

public class CreateNoteViewModel
{
    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    public string Content { get; set; } = string.Empty;
}
