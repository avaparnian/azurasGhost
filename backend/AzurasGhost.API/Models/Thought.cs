namespace AzurasGhost.API.Models;

public class Thought {
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public string Content { get; set; } = string.Empty;
}