namespace LibraryManagement.Models;

/// <summary>A title held by one library. Copy counts change only through the methods here.</summary>
public class Book : BaseEntity
{
    public int LibraryId { get; set; }
    public Library? Library { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public string Isbn { get; set; } = "";
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; private set; }
    public byte[] RowVersion { get; set; } = [];
    public ICollection<Loan> Loans { get; } = new List<Loan>();

    public int CopiesOnLoan => TotalCopies - AvailableCopies;

    public void SetTotalCopies(int total)
    {
        if (total < CopiesOnLoan)
            throw new BusinessRuleException($"{CopiesOnLoan} copies are on loan; total cannot be lower.");
        AvailableCopies = total - CopiesOnLoan;
        TotalCopies = total;
    }

    public void CheckOut()
    {
        if (AvailableCopies == 0) throw new BusinessRuleException("No copies are available.");
        AvailableCopies--;
    }

    public void CheckIn()
    {
        if (CopiesOnLoan == 0) throw new BusinessRuleException("No copies are on loan.");
        AvailableCopies++;
    }
}
