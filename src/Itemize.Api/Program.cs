using Itemize.Core.Data;
using Itemize.Core.Domain;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ItemizeDbContext>(options =>
    options
        .UseNpgsql(builder.Configuration.GetConnectionString("Itemize"))
        .UseSnakeCaseNamingConvention());

// Accounts: cookie login for the web app, bearer tokens for mobile.
builder.Services.AddAuthorization();
builder.Services.AddIdentityApiEndpoints<AppUser>()
    .AddEntityFrameworkStores<ItemizeDbContext>();

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGroup("/auth").MapIdentityApi<AppUser>();

app.Run();
