using Microsoft.EntityFrameworkCore;
using PortfolioFinal.DB;

var builder = WebApplication.CreateBuilder(args);

// Prefer Configuration so App Service "Connection strings" just works
var connection = builder.Configuration.GetConnectionString("AZURE_SQL_CONNECTIONSTRING")
                 ?? builder.Configuration["AZURE_SQL_CONNECTIONSTRING"];

if (string.IsNullOrWhiteSpace(connection))
{
    throw new InvalidOperationException("Connection string 'AZURE_SQL_CONNECTIONSTRING' not found. Set it in appsettings or App Service > Configuration.");
}

// Services
builder.Services.AddRazorPages();
builder.Services.AddScoped<PortfolioFinal.DB_Controllers.CRUD>();
builder.Services.AddScoped<PortfolioFinal.Templates.ContactTemp>();
builder.Services.AddLogging();
builder.Logging.AddDebug();

// Resilient SQL connections
builder.Services.AddDbContext<DbCon>(options =>
    options.UseSqlServer(connection, sql => sql.EnableRetryOnFailure()));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(new ExceptionHandlerOptions
    {
        ExceptionHandlingPath = "/Error",
        AllowStatusCode404Response = true
    });
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();
app.Run();

