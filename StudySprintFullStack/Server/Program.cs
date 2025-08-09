using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using StudySprint.Server.Data;

var builder = WebApplication.CreateBuilder(args);

// --- EF Core + SQLite path (App_Data) ---
var appData = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
Directory.CreateDirectory(appData);
var dbPath = Path.Combine(appData, "study.db");

builder.Services.AddDbContext<StudyContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

// MVC/Pages for default template
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

// --- Auto-migrate DB on startup (handy for dev/hackathons) ---
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<StudyContext>();
    db.Database.Migrate();
}

// Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseBlazorFrameworkFiles();
app.UseStaticFiles();
app.UseRouting();

app.MapRazorPages();
app.MapControllers();

// --- Minimal API endpoints ---
app.MapGet("/api/tasks", async (StudyContext db) =>
    await db.Tasks.AsNoTracking().ToListAsync());

app.MapPost("/api/tasks", async (StudyContext db, TaskItem t) =>
{
    db.Tasks.Add(t);
    await db.SaveChangesAsync();
    return Results.Created($"/api/tasks/{t.Id}", t);
});

app.MapPut("/api/tasks/{id:int}", async (StudyContext db, int id, TaskItem t) =>
{
    t.Id = id;
    db.Update(t);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapDelete("/api/tasks/{id:int}", async (StudyContext db, int id) =>
{
    var found = await db.Tasks.FindAsync(id);
    if (found is null) return Results.NotFound();
    db.Remove(found);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// Cards
app.MapGet("/api/cards", async (StudyContext db) =>
    await db.Cards.AsNoTracking().ToListAsync());

app.MapPost("/api/cards", async (StudyContext db, Card c) =>
{
    db.Cards.Add(c);
    await db.SaveChangesAsync();
    return Results.Created($"/api/cards/{c.Id}", c);
});

app.MapPut("/api/cards/{id:int}", async (StudyContext db, int id, Card c) =>
{
    c.Id = id;
    db.Update(c);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapDelete("/api/cards/{id:int}", async (StudyContext db, int id) =>
{
    var found = await db.Cards.FindAsync(id);
    if (found is null) return Results.NotFound();
    db.Remove(found);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapFallbackToFile("index.html");
app.Run();
