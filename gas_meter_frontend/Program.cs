
using gas_meter_frontend.Components;
using gas_meter_frontend.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Register controllers with antiforgery/view features support for [ValidateAntiForgeryToken].
builder.Services.AddControllersWithViews();

// Register Razor Components.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register authentication state for Blazor components.
builder.Services.AddCascadingAuthenticationState();

// Configure cookie authentication.
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "GasMeter.Admin.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;

        options.LoginPath = "/login";
        options.AccessDeniedPath = "/access-denied";

        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = false;
    });

// Register authorization services.
builder.Services.AddAuthorization();

// Register HttpClient for backend API communication.
builder.Services.AddHttpClient("GasMeterAPI", client =>
{
    string apiUrl = builder.Configuration["ApiSettings:BaseUrl"]
        ?? throw new InvalidOperationException(
            "ApiSettings:BaseUrl is not configured.");

    client.BaseAddress = new Uri(apiUrl);
});

// Register dashboard API service.
builder.Services.AddScoped<DashboardApiService>();

// Register consumer API service.
builder.Services.AddScoped<ConsumerApiService>();

// Register consumer details API service.
builder.Services.AddScoped<ConsumerDetailsApiService>();

// Register reports API service.
builder.Services.AddScoped<ReportsApiService>();

// Register toast notification service.
builder.Services.AddScoped<ToastService>();

// Register authentication API service.
builder.Services.AddScoped<AuthenticationApiService>();

var app = builder.Build();

// Configure HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute(
    "/not-found",
    createScopeForStatusCodePages: true);

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapControllers();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
