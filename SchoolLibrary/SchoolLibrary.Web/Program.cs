using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data;
using SchoolLibrary.Data.Repositories;
using SchoolLibrary.Services;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("Library")
    ?? throw new InvalidOperationException("Connection string 'Library' is missing.");

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<LibraryDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddScoped<IBookRepository, EfBookRepository>();
builder.Services.AddScoped<BookService>();
builder.Services.AddScoped<IGenreRepository, EfGenreRepository>();
builder.Services.AddScoped<GenreService>();
builder.Services.AddScoped<IReaderRepository, EfReaderRepository>();
builder.Services.AddScoped<ReaderService>();
builder.Services.AddScoped<ILoanRepository, EfLoanRepository>();
builder.Services.AddScoped<LoanService>();
builder.Services.AddScoped<IStatsRepository, EfStatsRepository>();
builder.Services.AddScoped<DashboardService>();

var app = builder.Build();
app.UseStaticFiles();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
