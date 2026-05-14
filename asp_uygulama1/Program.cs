using BusinnesLayer.Abstract;
using BusinnesLayer.Concreate;
using DataAccessLayer.Abstract;
using DataAccessLayer.Repositories;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login/Index";
    });

builder.Services.AddScoped<IAdminDal, EfAdminRepository>();
builder.Services.AddScoped<IAdminService, AdminManager>();

builder.Services.AddScoped<IBolumDal, BolumRepository>();
builder.Services.AddScoped<IBolumService, BolumManager>();

builder.Services.AddScoped<IMalzemeDal, MalzemeRepository>();
builder.Services.AddScoped<IMalzemeService, MalzemeManager>();

builder.Services.AddScoped<IStokDal, StokRepository>();
builder.Services.AddScoped<IStokService, StokManager>();

builder.Services.AddScoped<ITalepDal, TalepRepository>();
builder.Services.AddScoped<ITalepService, TalepManager>();

builder.Services.AddScoped<IMalzemeOneriDal, EfMalzemeOneriRepository>();
builder.Services.AddScoped<IMalzemeOneriService, MalzemeOneriManager>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// HTTPS yönlendirmesi (http -> https) geliştirici sertifikası gerektirir.
// Sertifika yoksa uygulama çalışmayı durdurabiliyor; bu yüzden Development modunda kapatıyoruz.
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
