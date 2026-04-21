using AttendanceSystem.Dashboard.Components;
using AttendanceSystem.Dashboard.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddAntiforgery();

// API client
var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "https://localhost:5001";

// Auth state is per user/circuit in Blazor Server
builder.Services.AddScoped<AttendanceSystem.Dashboard.Services.AuthState>();

// Handler can be transient since it resolves scoped auth state
builder.Services.AddTransient<AttendanceSystem.Dashboard.Services.AuthHeaderHandler>();

// ApiClient uses the auth handler for protected API calls
builder.Services.AddHttpClient<AttendanceSystem.Dashboard.Services.ApiClient>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
})
.AddHttpMessageHandler<AttendanceSystem.Dashboard.Services.AuthHeaderHandler>();

// AuthService is used for login/register and can also use the auth handler safely
builder.Services.AddHttpClient<AttendanceSystem.Dashboard.Services.AuthService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
})
.AddHttpMessageHandler<AttendanceSystem.Dashboard.Services.AuthHeaderHandler>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
    app.UseHttpsRedirection();
}


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
