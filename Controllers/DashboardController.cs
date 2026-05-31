using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleAuthMvc.Models;

namespace SimpleAuthMvc.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly IAppRepository _repository;

    public DashboardController(IAppRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = GetCurrentUserId();
        var notes = await _repository.GetNotesForUserAsync(userId);
        return View(new DashboardViewModel { Notes = notes });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddNote(DashboardViewModel model)
    {
        var userId = GetCurrentUserId();
        if (!ModelState.IsValid)
        {
            model.Notes = await _repository.GetNotesForUserAsync(userId);
            return View("Index", model);
        }

        await _repository.AddNoteAsync(userId, model.NewNote.Title, model.NewNote.Content);
        return RedirectToAction(nameof(Index));
    }

    private int GetCurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out var userId)
            ? userId
            : throw new InvalidOperationException("Authenticated user is missing a valid id claim.");
    }
}
