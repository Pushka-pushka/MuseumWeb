using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using MuseumWeb.Domain;
using MuseumWeb.Domain.Repositories.Abstract;
using MuseumWeb.Domain.Repositories.EF;
using MuseumWeb.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgresConnection"))
        .ConfigureWarnings(warnings=>warnings.Ignore(RelationalEventId.PendingModelChangesWarning)));


var projectConfig = new Config();
builder.Configuration.GetSection("Project").Bind(projectConfig);
builder.Services.AddSingleton(projectConfig);

builder.Services.AddTransient<ITextFieldsRepository, EFTextFieldsRepository>();
builder.Services.AddTransient<IServiceItemRepository, EFServiceItemRepository>(); // в рамках одного запроса может быть создано множество объектов
builder.Services.AddTransient<DataManager>(); 

//builder.Services.AddDbContext<AppDbContext>(x => x.UseNpgsql(Config.ConnectionString));

builder.Services.AddIdentity<IdentityUser, IdentityRole>(opts =>
{
    opts.User.RequireUniqueEmail = true;
    opts.Password.RequiredLength = 6;
    opts.Password.RequireNonAlphanumeric = false;
    opts.Password.RequireLowercase = false;
    opts.Password.RequireUppercase = false;
    opts.Password.RequireDigit = false;
}).AddEntityFrameworkStores<AppDbContext>().AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "Museum";
    options.Cookie.HttpOnly = true;
    options.LoginPath = "/account/login";
    options.AccessDeniedPath = "/Account/AccessDenied";;
    options.SlidingExpiration = true;

});

builder.Services.AddAuthorization(a =>
{
    a.AddPolicy("AdminArea",policy=>policy.RequireRole("admin"));
});

// builder.Services.AddControllersWithViews(c =>
// { 
//     c.Conventions.Add(new AdminAreaAuthorization("Admin", "AdminArea"));
// });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminPolicy", policy =>
    {
        policy.RequireRole("admin");
        policy.RequireAuthenticatedUser();
        policy.AuthenticationSchemes.Add("Identity.Application");
    });
});





var app = builder.Build();

if (app.Environment.IsDevelopment()) app.UseDeveloperExceptionPage();

app.UseStaticFiles();
app.UseRouting();
app.UseCookiePolicy();
app.UseAuthentication();
app.UseAuthorization();


// app.MapControllerRoute(
//     name: "admin",
//     pattern: "{area:exists}/{controller=home}/{action=Index}/{id?}"
// );

app.MapControllerRoute(
    name: "areaRoute",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
    

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
    );


//app.MapGet("/", () => "Hello World!");

app.Run();