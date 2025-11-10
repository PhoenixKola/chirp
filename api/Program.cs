using Api.Contracts;
using Api.Data;
using Api.Domain;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddCors(o =>
    o.AddPolicy("web", p =>
        p.WithOrigins("http://localhost:3000")
         .AllowAnyHeader()
         .AllowAnyMethod()
         .AllowCredentials()));

var app = builder.Build();

app.UseCors("web");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/healthz", () => Results.Ok(new { ok = true }));

app.MapPost("/users", async (AppDbContext db, CreateUserRequest req) =>
{
    var exists = await db.Users.AnyAsync(x => x.Username == req.Username);
    if (exists) return Results.Conflict();
    var user = new User { Username = req.Username, DisplayName = req.DisplayName, Bio = req.Bio };
    db.Users.Add(user);
    await db.SaveChangesAsync();
    return Results.Created($"/users/{user.Id}", new UserResponse(user.Id, user.Username, user.DisplayName, user.Bio, user.CreatedAt));
});

app.MapGet("/users/{id:guid}", async (AppDbContext db, Guid id) =>
{
    var u = await db.Users.FindAsync(id);
    if (u is null) return Results.NotFound();
    return Results.Ok(new UserResponse(u.Id, u.Username, u.DisplayName, u.Bio, u.CreatedAt));
});

app.MapPost("/posts", async (AppDbContext db, CreatePostRequest req) =>
{
    var user = await db.Users.FindAsync(req.UserId);
    if (user is null) return Results.BadRequest();
    var post = new Post { UserId = req.UserId, Content = req.Content };
    db.Posts.Add(post);
    await db.SaveChangesAsync();
    return Results.Created($"/posts/{post.Id}", new { post.Id });
});

app.MapGet("/feed", async (AppDbContext db, int take = 20) =>
{
    var q = db.Posts.Include(p => p.User).Include(p => p.Likes).Include(p => p.Comments)
        .OrderByDescending(p => p.CreatedAt).Take(Math.Clamp(take, 1, 50));
    var items = await q.Select(p =>
        new PostResponse(p.Id, p.Content, p.CreatedAt, p.UserId, p.User.Username, p.User.DisplayName, p.Likes.Count, p.Comments.Count)
    ).ToListAsync();
    return Results.Ok(items);
});

app.Run();