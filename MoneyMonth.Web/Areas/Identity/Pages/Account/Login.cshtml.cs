using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MoneyMonth.Domain.Entities;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace MoneyMonth.Web.Areas.Identity.Pages.Account;

public class LoginModel : PageModel
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ILogger<LoginModel> _logger;
    private readonly IConfiguration _configuration;
    private readonly HttpClient _httpClient;

    public LoginModel(SignInManager<ApplicationUser> signInManager, ILogger<LoginModel> logger, IConfiguration configuration, HttpClient httpClient)
    {
        _signInManager = signInManager;
        _logger = logger;
        _configuration = configuration;
        _httpClient = httpClient;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new InputModel();

    public IList<AuthenticationScheme> ExternalLogins { get; set; } = new List<AuthenticationScheme>();

    public string? ReturnUrl { get; set; }

    [TempData]
    public string ErrorMessage { get; set; } = string.Empty;

    public class InputModel
    {
        [Required(ErrorMessage = "O Email é obrigatório.")]
        [EmailAddress(ErrorMessage = "Email inválido.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "A Senha é obrigatória.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Lembrar de mim?")]
        public bool RememberMe { get; set; }
        
        public string? RecaptchaToken { get; set; }
    }

    public async Task OnGetAsync(string? returnUrl = null)
    {
        if (!string.IsNullOrEmpty(ErrorMessage))
        {
            ModelState.AddModelError(string.Empty, ErrorMessage);
        }

        returnUrl ??= Url.Content("~/");
        await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);
        ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
        ReturnUrl = returnUrl;
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        returnUrl ??= Url.Content("~/");
        ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

        var recaptchaSecret = _configuration["Recaptcha:SecretKey"];
        if (!string.IsNullOrEmpty(recaptchaSecret) && recaptchaSecret != "SUA_CHAVE_SECRETA_V3_AQUI")
        {
            if (string.IsNullOrEmpty(Input.RecaptchaToken))
            {
                ModelState.AddModelError(string.Empty, "Validação de segurança falhou. Tente novamente.");
                return Page();
            }

            var response = await _httpClient.PostAsync($"https://www.google.com/recaptcha/api/siteverify?secret={recaptchaSecret}&response={Input.RecaptchaToken}", null);
            var jsonString = await response.Content.ReadAsStringAsync();
            var recaptchaResult = JsonSerializer.Deserialize<RecaptchaResponse>(jsonString);
            
            if (recaptchaResult == null || !recaptchaResult.Success || recaptchaResult.Score < 0.5m)
            {
                ModelState.AddModelError(string.Empty, "Acesso negado (Robô detectado).");
                return Page();
            }
        }

        if (ModelState.IsValid)
        {
            var result = await _signInManager.PasswordSignInAsync(Input.Email, Input.Password, Input.RememberMe, lockoutOnFailure: false);
            if (result.Succeeded)
            {
                _logger.LogInformation("Usuário logado.");
                return LocalRedirect(returnUrl);
            }
            if (result.RequiresTwoFactor)
            {
                return RedirectToPage("./LoginWith2fa", new { ReturnUrl = returnUrl, RememberMe = Input.RememberMe });
            }
            if (result.IsLockedOut)
            {
                _logger.LogWarning("Conta bloqueada.");
                return RedirectToPage("./Lockout");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Tentativa de login inválida. Verifique e-mail e senha, ou se já confirmou seu e-mail.");
                return Page();
            }
        }

        return Page();
    }
}
