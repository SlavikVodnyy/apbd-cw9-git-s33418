using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleAuthMvc.Models;

namespace SimpleAuthMvc.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IAppRepository _repository;

    public AdminController(IAppRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var users = await _repository.GetUsersAsync();
        return View(new AdminViewModel { Users = users });
    }
}
