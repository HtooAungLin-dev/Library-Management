namespace LibraryManagement.Models;

/// <summary>Fields every table shares.</summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
