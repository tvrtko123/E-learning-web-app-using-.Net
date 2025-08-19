using BlazorApp3.Data;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using BlazorApp3.Services;
using Microsoft.AspNetCore.Localization;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

var isDevelopment = builder.Environment.IsDevelopment();
Console.WriteLine($"Is Development Environment: {isDevelopment}");

builder.Services.AddHttpClient();
builder.Services.AddHttpContextAccessor();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDataProtection();
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthenticationStateProvider>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<RoleService>();
builder.Services.AddScoped<CheckAuthorizationFilter>();
builder.Services.AddScoped<AdminAuthorizationFilter>();
builder.Services.AddScoped<CheckEnrollmentFilter>();
builder.Services.AddScoped<RequireLoginFilter>();
builder.Services.AddScoped<RequireStudentRoleFilter>();
builder.Services.AddHostedService<ExpiredTestSubmissionService>();
builder.Services.AddScoped<IStudentFuzzyStatService, StudentFuzzyStatService>();
builder.Services.AddScoped<ConceptRecommendationService>();

builder.Services.AddControllersWithViews();


var app = builder.Build();

var supportedCultures = new[] { new CultureInfo("hr-HR") };

app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("hr-HR"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Shared/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapControllers();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Run the application
app.Run();
