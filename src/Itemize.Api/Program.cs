using System.Text.Json.Serialization;
using Itemize.Api.Features;
using Itemize.Core.Analytics;
using Itemize.Core.Common;
using Itemize.Core.Data;
using Itemize.Core.Domain;
using Itemize.Core.Receipts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Local development reads secrets from the repo-root .env file (gitignored; see .env.example).
// Its values become environment variables, which override appsettings.json. Variables already
// set in your shell win over .env. In production, real environment variables are used instead.
if (builder.Environment.IsDevelopment())
{
    DotNetEnv.Env.NoClobber().TraversePath().Load();
    builder.Configuration.AddEnvironmentVariables();
}

builder.Services.AddDbContext<ItemizeDbContext>(options =>
    options
        .UseNpgsql(builder.Configuration.GetConnectionString("Itemize"))
        .UseSnakeCaseNamingConvention());

// Accounts: cookie login for the web app, bearer tokens for mobile.
builder.Services.AddAuthorization();
builder.Services.AddIdentityApiEndpoints<AppUser>()
    .AddEntityFrameworkStores<ItemizeDbContext>();

// JSON as the web app expects it: camelCase fields (the default), enums in snake_case
// ("needs_review"), and optional fields left out rather than sent as null.
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(EnumNames.Policy));
    options.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
});

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<DashboardAnalytics>();
builder.Services.AddScoped<ReceiptQueries>();

builder.Services.AddOpenApi();

var app = builder.Build();

// `dotnet run --project src/Itemize.Api -- --seed-demo` fills the database with demo data, then exits.
if (args.Contains("--seed-demo"))
{
    if (!app.Environment.IsDevelopment())
    {
        throw new InvalidOperationException("--seed-demo only runs in Development.");
    }

    using var scope = app.Services.CreateScope();
    var count = await DemoData.SeedAsync(
        scope.ServiceProvider.GetRequiredService<ItemizeDbContext>(),
        scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>(),
        TimeProvider.System);
    Console.WriteLine($"Seeded {count} receipts. Log in as {DemoData.Email} / {DemoData.Password}");
    return;
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    // In development the web app reaches the API through Vite's proxy over plain HTTP.
    app.UseHttpsRedirection();
}

// Every endpoint lives under /api, so the web app's dev server and the production
// reverse proxy can send /api/* to this backend and everything else to the frontend.
app.MapGroup("/api").MapItemizeEndpoints();

app.Run();
