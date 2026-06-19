using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MoneyMonth.Application.DTOs;
using MoneyMonth.Domain.Entities;
using MoneyMonth.Domain.Interfaces;

namespace MoneyMonth.Web.Controllers;

[Authorize]
public class AccountController : Controller
{
    private readonly IAccountRepository _accountRepository;
    private readonly UserManager<ApplicationUser> _userManager;

    public AccountController(IAccountRepository accountRepository, UserManager<ApplicationUser> userManager)
    {
        _accountRepository = accountRepository;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null) return Challenge();

        var accounts = await _accountRepository.GetByUserIdAsync(userId);
        return View(accounts);
    }

    public IActionResult Create()
    {
        return View(new AccountFormDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AccountFormDto model)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null) return Challenge();

        if (ModelState.IsValid)
        {
            var account = new Account
            {
                Name = model.Name,
                Balance = model.Balance,
                UserId = userId
            };
            await _accountRepository.AddAsync(account);
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }
}
