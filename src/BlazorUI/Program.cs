using MTwoMResrvationSystem.BlazorUI.Components;
using MTwoMResrvationSystem.BlazorUI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var apiBase = new Uri(builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5094");

builder.Services.AddHttpClient<LoanService>(client => client.BaseAddress = apiBase);
builder.Services.AddHttpClient<AssetService>(client => client.BaseAddress = apiBase);
builder.Services.AddHttpClient<ReservationService>(client => client.BaseAddress = apiBase);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
