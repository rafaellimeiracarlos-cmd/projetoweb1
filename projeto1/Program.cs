using Microsoft.AspNetCore.Authentication.Cookies;
using projeto1.repositorio;

var builder = WebApplication.CreateBuilder(args);
 

//configurar o servico de autenticacao do sistema

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme);
 .AddCookiee(Options =>

 {
     Options.LoginPath = "/Usuario/Logar";
     Options.AccessDeniedPath = "/Usuario/AcessoNegado";
 });
builder.Services.AddScoped<usuariorepositorio>();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
