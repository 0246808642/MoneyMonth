using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MoneyMonth.Application.DTOs;
using MoneyMonth.Domain.Entities;
using MoneyMonth.Domain.Interfaces;

namespace MoneyMonth.Web.Controllers;

[Authorize]
public class TransactionController : Controller
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly UserManager<ApplicationUser> _userManager;

    public TransactionController(
        ITransactionRepository transactionRepository,
        IAccountRepository accountRepository,
        ICategoryRepository categoryRepository,
        UserManager<ApplicationUser> userManager)
    {
        _transactionRepository = transactionRepository;
        _accountRepository = accountRepository;
        _categoryRepository = categoryRepository;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null) return Challenge();

        var transactions = await _transactionRepository.GetByUserIdAsync(userId);
        return View(transactions);
    }

    public async Task<IActionResult> Create()
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null) return Challenge();

        var accounts = await _accountRepository.GetByUserIdAsync(userId);
        var categories = await _categoryRepository.GetByUserIdAsync(userId);

        ViewBag.Accounts = new SelectList(accounts, "Id", "Name");
        ViewBag.Categories = new SelectList(categories, "Id", "Name");

        return View(new TransactionFormDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TransactionFormDto model)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null) return Challenge();

        if (ModelState.IsValid)
        {
            var transaction = new Transaction
            {
                Description = model.Description,
                Amount = model.Amount,
                Date = model.Date.ToUniversalTime(),
                Type = model.Type,
                CategoryId = model.CategoryId,
                AccountId = model.AccountId,
                UserId = userId
            };

            await _transactionRepository.AddAsync(transaction);

            // Atualiza o saldo da conta vinculada
            var account = await _accountRepository.GetByIdAsync(model.AccountId, userId);
            if (account != null)
            {
                if (model.Type == MoneyMonth.Domain.Enums.TransactionType.Income)
                    account.Balance += model.Amount;
                else
                    account.Balance -= model.Amount;
                
                await _accountRepository.UpdateAsync(account);
            }

            return RedirectToAction(nameof(Index));
        }

        var accounts = await _accountRepository.GetByUserIdAsync(userId);
        var categories = await _categoryRepository.GetByUserIdAsync(userId);
        ViewBag.Accounts = new SelectList(accounts, "Id", "Name", model.AccountId);
        ViewBag.Categories = new SelectList(categories, "Id", "Name", model.CategoryId);

        return View(model);
    }
}
