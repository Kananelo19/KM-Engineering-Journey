using Microsoft.EntityFrameworkCore;
using OpportunityOS.Web.Data;
using OpportunityOS.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Register the SQLite database.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Register MVC.
builder.Services.AddControllersWithViews();

// Register the AI service and HttpClient.
builder.Services.AddHttpClient<IAIService, OllamaService>();
builder.Services.AddHttpClient<BusinessAnalysisAgent>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();