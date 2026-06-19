using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MoneyMonth.Domain.Entities;
using MoneyMonth.Domain.Interfaces;
using MoneyMonth.Infrastructure.Data;
using MoneyMonth.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<ApplicationUser>(options => {
    options.SignIn.RequireConfirmedAccount = true;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<AppDbContext>();

builder.Services.AddTransient<Microsoft.AspNetCore.Identity.UI.Services.IEmailSender, MoneyMonth.Web.Services.SmtpEmailSender>();
builder.Services.AddHttpClient();

// DI para Repositórios e Serviços
builder.Services.AddScoped<MoneyMonth.Domain.Interfaces.IAccountRepository, MoneyMonth.Infrastructure.Repositories.AccountRepository>();
builder.Services.AddScoped<MoneyMonth.Domain.Interfaces.ICategoryRepository, MoneyMonth.Infrastructure.Repositories.CategoryRepository>();
builder.Services.AddScoped<MoneyMonth.Domain.Interfaces.ITransactionRepository, MoneyMonth.Infrastructure.Repositories.TransactionRepository>();
builder.Services.AddScoped<MoneyMonth.Application.Services.IDashboardService, MoneyMonth.Application.Services.DashboardService>();

builder.Services.AddControllersWithViews();

// Register Repositories
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<ApplicationUser>>();
    if (!userManager.Users.Any())
    {
        var defaultUser = new ApplicationUser 
        { 
            UserName = "admin@moneymonth.com", 
            Email = "admin@moneymonth.com", 
            EmailConfirmed = true, 
            FirstName = "Admin", 
            LastName = "MoneyMonth" 
        };
        await userManager.CreateAsync(defaultUser, "Admin123!");
    }
}

app.Run();
