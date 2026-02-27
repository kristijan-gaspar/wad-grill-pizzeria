using BL.Interfaces;
using BL.Services;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<GrillPizzeriaNarudzbeDbFinalContext>(options => {
    options.UseSqlServer("name=ConnectionStrings:DefaultConnection");
});

// Add services 
builder.Services.AddControllersWithViews();

// Registering AutoMapper
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<BL.AutoMapper.MappingProfile>();
    cfg.AddProfile<WebApp.AutoMapper.MappingProfile>();
});


// Registering services
builder.Services.AddScoped<IKategorijaService,KategorijaService>();
builder.Services.AddScoped<IKategorijaRepository, KategorijaRepository>();
builder.Services.AddScoped<IHranaService, HranaService>();
builder.Services.AddScoped<IHranaRepository, HranaRepository>();
builder.Services.AddScoped<ILogService, LogService>();
builder.Services.AddScoped<ILogRepository, LogRepository>();
builder.Services.AddScoped<IKorisnikService, KorisnikService>();
builder.Services.AddScoped<IKorisnikRepository, KorisnikRepository>();
builder.Services.AddScoped<IAlergenService, AlergenService>();
builder.Services.AddScoped<IAlergenRepository,AlergenRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<INarudzbaRepository, NarudzbaRepository>();
builder.Services.AddScoped<INarudzbaService, NarudzbaService>();

builder.Services.AddHttpContextAccessor();


builder.Services.AddAuthentication()
  .AddCookie(options =>
  {
      options.LoginPath = "/Account/Login";
      options.LogoutPath = "/Account/Logout";
      options.AccessDeniedPath = "/User/Forbidden";
      options.SlidingExpiration = true;
      options.ExpireTimeSpan = TimeSpan.FromMinutes(20);
  });

builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(10);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseSession();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Landing}/{id?}");

app.Run();
