using VFR_CPChatbot.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient();

// Register services as singletons (stateless services)
builder.Services.AddSingleton<SqliteService>();
builder.Services.AddSingleton<DatabaseService>();
builder.Services.AddSingleton<OllamaService>();
builder.Services.AddSingleton<ChatOrchestrator>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Chat}/{action=Index}/{id?}");

app.Run();
