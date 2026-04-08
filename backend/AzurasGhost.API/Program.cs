using AzurasGhost.API;
using AzurasGhost.API.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite("Data Source =azurasghost.db"));

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment()) {
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// THOUGHTS
app.MapGet("/api/thoughts", async (AppDbContext db) => {
    return await db.Thoughts.ToListAsync();
});
app.MapPost("/api/thoughts", async (AppDbContext db, Thought thought) => {
    db.Thoughts.Add(thought);
    await db.SaveChangesAsync();
    return Results.Created($"/api/thoughts{thought.Id}", thought);
});

// SONG
app.MapGet("api/song", async (AppDbContext db) => {
    return await db.Songs.FirstOrDefaultAsync();
});
app.MapPut("api/song", async (AppDbContext db, Song song) => {
    var existing = await db.Songs.FirstOrDefaultAsync();

    if (existing is null) {
        db.Songs.Add(song);
    }
    else {
        existing.Artist = song.Artist;
        existing.Title = song.Title;
        existing.Image = song.Image;
    }

    await db.SaveChangesAsync();
    return Results.Ok(existing ?? song);
});

app.Run();