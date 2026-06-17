using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using MoneyMonth.Domain.Entities;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace MoneyMonth.Web.Areas.Identity.Pages.Account;

public class RegisterModel : PageModel
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IUserStore<ApplicationUser> _userStore;
    private readonly ILogger<RegisterModel> _logger;
    private readonly IEmailSender _emailSender;
    private readonly IConfiguration _configuration;
    private readonly HttpClient _httpClient;

    public RegisterModel(
        UserManager<ApplicationUser> userManager,
        IUserStore<ApplicationUser> userStore,
        SignInManager<ApplicationUser> signInManager,
        ILogger<RegisterModel> logger,
        IEmailSender emailSender,
        IConfiguration configuration,
        HttpClient httpClient)
    {
        _userManager = userManager;
        _userStore = userStore;
        _signInManager = signInManager;
        _logger = logger;
        _emailSender = emailSender;
        _configuration = configuration;
        _httpClient = httpClient;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new InputModel();

    public string? ReturnUrl { get; set; }

    public class InputModel
    {
        [Required(ErrorMessage = "O Email é obrigatório.")]
        [EmailAddress(ErrorMessage = "Email inválido.")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "O Nome é obrigatório.")]
        [Display(Name = "Nome")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "O Sobrenome é obrigatório.")]
        [Display(Name = "Sobrenome")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "A Senha é obrigatória.")]
        [StringLength(100, ErrorMessage = "A {0} deve ter pelo menos {2} e no máximo {1} caracteres.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Senha")]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Confirmação de Senha")]
        [Compare("Password", ErrorMessage = "A senha e a confirmação de senha não coincidem.")]
        public string ConfirmPassword { get; set; } = string.Empty;
        
        public string? RecaptchaToken { get; set; }
    }

    public void OnGet(string? returnUrl = null)
    {
        ReturnUrl = returnUrl;
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        returnUrl ??= Url.Content("~/");
        
        // Validate reCAPTCHA
        var recaptchaSecret = _configuration["Recaptcha:SecretKey"];
        if (!string.IsNullOrEmpty(recaptchaSecret) && recaptchaSecret != "SUA_CHAVE_SECRETA_V3_AQUI")
        {
            if (string.IsNullOrEmpty(Input.RecaptchaToken))
            {
                ModelState.AddModelError(string.Empty, "Validação de segurança (reCAPTCHA) falhou. Tente novamente.");
                return Page();
            }

            var response = await _httpClient.PostAsync($"https://www.google.com/recaptcha/api/siteverify?secret={recaptchaSecret}&response={Input.RecaptchaToken}", null);
            var jsonString = await response.Content.ReadAsStringAsync();
            var recaptchaResult = JsonSerializer.Deserialize<RecaptchaResponse>(jsonString);
            
            if (recaptchaResult == null || !recaptchaResult.Success || recaptchaResult.Score < 0.5m)
            {
                ModelState.AddModelError(string.Empty, "Validação de segurança falhou (Robô detectado).");
                return Page();
            }
        }

        if (ModelState.IsValid)
        {
            var user = CreateUser();
            user.FirstName = Input.FirstName;
            user.LastName = Input.LastName;

            await _userStore.SetUserNameAsync(user, Input.Email, CancellationToken.None);
            var emailStore = (IUserEmailStore<ApplicationUser>)_userStore;
            await emailStore.SetEmailAsync(user, Input.Email, CancellationToken.None);
            
            var result = await _userManager.CreateAsync(user, Input.Password);

            if (result.Succeeded)
            {
                _logger.LogInformation("Novo usuário criado com senha.");

                var userId = await _userManager.GetUserIdAsync(user);
                var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                var callbackUrl = Url.Page(
                    "/Account/ConfirmEmail",
                    pageHandler: null,
                    values: new { area = "Identity", userId = userId, code = code, returnUrl = returnUrl },
                    protocol: Request.Scheme);

                await _emailSender.SendEmailAsync(Input.Email, "Confirme seu e-mail do MoneyMonth",
                    $"<div style='font-family:sans-serif;color:#333;padding:20px;max-width:600px;margin:0 auto;border:1px solid #ddd;border-radius:10px;'>" +
                    $"<h2 style='color:#e11d48;'>Bem-vindo ao MoneyMonth!</h2>" +
                    $"<p>Para ativar sua conta e começar a controlar seus gastos, por favor confirme seu email clicando no botão abaixo:</p>" +
                    $"<a href='{HtmlEncoder.Default.Encode(callbackUrl!)}' style='display:inline-block;padding:12px 24px;background-color:#e11d48;color:#fff;text-decoration:none;border-radius:6px;font-weight:bold;margin-top:15px;'>Confirmar Meu E-mail</a>" +
                    $"</div>");

                if (_userManager.Options.SignIn.RequireConfirmedAccount)
                {
                    return RedirectToPage("RegisterConfirmation", new { email = Input.Email, returnUrl = returnUrl });
                }
                else
                {
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return LocalRedirect(returnUrl);
                }
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }

        return Page();
    }

    private ApplicationUser CreateUser()
    {
        try
        {
            return Activator.CreateInstance<ApplicationUser>();
        }
        catch
        {
            throw new InvalidOperationException($"Não é possível criar a instância de '{nameof(ApplicationUser)}'.");
        }
    }
}

public class RecaptchaResponse
{
    [System.Text.Json.Serialization.JsonPropertyName("success")]
    public bool Success { get; set; }
    
    [System.Text.Json.Serialization.JsonPropertyName("score")]
    public decimal Score { get; set; }
}
