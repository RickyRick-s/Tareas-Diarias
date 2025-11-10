using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Radzen;
using TareasBlazor.Components;
using TareasBlazor.Data;

string dbPassword = Environment.GetEnvironmentVariable("DB_PASSWORDC");

var builder = WebApplication.CreateBuilder(args);

string rawConnection = builder.Configuration.GetConnectionString("TareasBlazorContext");
string connectionString = rawConnection.Replace("{dbPassword}", dbPassword);

builder.Services.AddDbContextFactory<TareasBlazorContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddServerSideBlazor()
    .AddCircuitOptions(options => { options.DetailedErrors = true; });

builder.Services.AddRadzenComponents();
builder.Services.AddQuickGridEntityFrameworkAdapter();
builder.Services.AddDatabaseDeveloperPageExceptionFilter();


builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();


builder.Services.AddHttpClient();


builder.Services.AddControllers();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
    app.UseMigrationsEndPoint();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.MapControllers();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

AppDomain.CurrentDomain.UnhandledException += (sender, args) =>
{
    Console.WriteLine($"Unhandled exception: {args.ExceptionObject}");
};


AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
{
    Console.WriteLine("Excepción no controlada: " + e.ExceptionObject);
};

app.Run();
