using SQLite;

namespace ManagerSnippet.Models;

public class Snippet
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public string Vector { get; set; } = string.Empty;
}