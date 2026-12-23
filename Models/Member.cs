namespace LibraryManagement.Models;

/// <summary>A person who can borrow books from their library.</summary>
public class Member : BaseEntity
{
    public int LibraryId { get; set; }
    public Library? Library { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public ICollection<Loan> Loans { get; } = new List<Loan>();
}
