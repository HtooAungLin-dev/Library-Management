namespace LibraryManagement.Models;

/// <summary>One member borrowing one copy of a book.</summary>
public class Loan : BaseEntity
{
    public int BookId { get; set; }
    public Book? Book { get; set; }
    public int MemberId { get; set; }
    public Member? Member { get; set; }
    public DateTime DueAt { get; set; }
    public DateTime? ReturnedAt { get; private set; }

    public void Return()
    {
        if (ReturnedAt is not null) throw new BusinessRuleException("This loan is already returned.");
        ReturnedAt = DateTime.UtcNow;
    }
}
