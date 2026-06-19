using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MoneyMonth.Application.DTOs;
using MoneyMonth.Domain.Entities;
using MoneyMonth.Domain.Interfaces;

namespace MoneyMonth.Web.Controllers;

[Authorize]
public class CategoryController : Controller
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly UserManager<ApplicationUser> _userManager;

    public CategoryController(ICategoryRepository categoryRepository, UserManager<ApplicationUser> userManager)
    {
        _categoryRepository = categoryRepository;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null) return Challenge();

        var categories = await _categoryRepository.GetByUserIdAsync(userId);
        return View(categories);
    }

    public IActionResult Create()
    {
        return View(new CategoryFormDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryFormDto model)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null) return Challenge();

        if (ModelState.IsValid)
        {
            var category = new Category
            {
                Name = model.Name,
                Color = model.Color,
                UserId = userId
            };
            await _categoryRepository.AddAsync(category);
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }
}
