using gas_meter_frontend.Components;
using gas_meter_frontend.Services;

var builder = WebApplication.CreateBuilder(args);

// Register Razor Components.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register HttpClient for backend API communication.
builder.Services.AddHttpClient("GasMeterAPI", client =>
{
    string apiUrl = builder.Configuration["ApiSettings:BaseUrl"]!;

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
app.UseAntiforgery();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();