using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddDbContext<ArticleDb>(o => o.UseInMemoryDatabase("Articles"));

var app = builder.Build();
if (app.Environment.IsDevelopment()) app.MapOpenApi();

app.MapPost("/api/NewArticle", async (ArticleInput input, ArticleDb db) =>
{
    var article = new Article { Id = Guid.NewGuid(), Title = input.Title };
    db.Articles.Add(article);
    await db.SaveChangesAsync();
    return Results.Created($"/api/article/queries/GetArticleById/{article.Id}",
        new ArticleDto(article.Id, article.Title));
});

app.MapPost("/api/UpdateArticle/{id:guid}", async (Guid id, ArticleInput input, ArticleDb db) =>
{
    var article = await db.Articles.FindAsync(id);
    if (article is null) return Results.NotFound();

    article.Title = input.Title;
    await db.SaveChangesAsync();
    return Results.Ok(new ArticleDto(article.Id, article.Title));
});

app.Run();

public class Article
{
    public Guid Id { get; set; }
    public string Title { get; set; } = "";
}

public record ArticleInput(string Title);
public record ArticleDto(Guid Id, string Title);

public class ArticleDb(DbContextOptions<ArticleDb> options) : DbContext(options)
{
    public DbSet<Article> Articles => Set<Article>();
}