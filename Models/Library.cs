namespace LibraryManagement.Models;

/// <summary>A library branch. It owns books and members.</summary>
public class Library : BaseEntity
{
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";
    public ICollection<Book> Books { get; } = new List<Book>();
    public ICollection<Member> Members { get; } = new List<Member>();
}
