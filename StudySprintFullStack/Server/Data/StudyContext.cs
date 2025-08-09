using Microsoft.EntityFrameworkCore;

namespace StudySprint.Server.Data;

public class StudyContext : DbContext
{
    public StudyContext(DbContextOptions<StudyContext> options) : base(options) { }

    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<Card>     Cards => Set<Card>();
}

public class TaskItem
{
    public int Id { get; set; }
    public string Text { get; set; } = "";
    public bool Done { get; set; }
}

public class Card
{
    public int Id { get; set; }
    public string Q { get; set; } = "";
    public string A { get; set; } = "";
    public int DueDays { get; set; } = 0;
}
