using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddDbContext<ArticleDb>(o => o.UseInMemoryDatabase("Articles"));

var app = builder.Build();
if (app.Environment.IsDevelopment()) app.MapOpenApi();

// Dummy-Daten
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ArticleDb>();
    db.Articles.AddRange(
        new Article { Id = Guid.Parse("6643e036-52f6-4391-95c4-6e230b668859"), Title = "Schokolade" },
        new Article { Id = Guid.NewGuid(), Title = "Praline" },
        new Article { Id = Guid.NewGuid(), Title = "Truffe" });
    db.SaveChanges();
}

app.MapGet("/api/GetAllArticles", async (ArticleDb db) =>
    await db.Articles.Select(a => new ArticleDto(a.Id, a.Title)).ToListAsync());

app.MapGet("/api/GetArticleById/{id:guid}", async (Guid id, ArticleDb db) =>
    await db.Articles.FindAsync(id) is Article a
        ? Results.Ok(new ArticleDto(a.Id, a.Title))
        : Results.NotFound());

app.Run();

public class Article
{
    public Guid Id { get; set; }
    public string Title { get; set; } = "";
}

public record ArticleDto(Guid Id, string Title);

public class ArticleDb(DbContextOptions<ArticleDb> options) : DbContext(options)
{
    public DbSet<Article> Articles => Set<Article>();
}