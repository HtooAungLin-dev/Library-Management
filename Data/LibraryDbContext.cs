using LibraryManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Data;

/// <summary>Maps the C# classes to SQL Server tables. EF sends values as SQL parameters.</summary>
public class LibraryDbContext(DbContextOptions<LibraryDbContext> options) : DbContext(options)
{
    public DbSet<Library> Libraries => Set<Library>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Loan> Loans => Set<Loan>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Library>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(150);
            e.Property(x => x.Address).HasMaxLength(300);
        });

        b.Entity<Book>(e =>
        {
            e.Property(x => x.Title).HasMaxLength(200);
            e.Property(x => x.Author).HasMaxLength(150);
            e.Property(x => x.Isbn).HasMaxLength(20);
            e.Property(x => x.AvailableCopies);
            e.Property(x => x.RowVersion).IsRowVersion();
            e.HasIndex(x => new { x.LibraryId, x.Isbn }).IsUnique();
            e.ToTable(t => t.HasCheckConstraint("CK_Books_Copies",
                "[AvailableCopies] >= 0 AND [AvailableCopies] <= [TotalCopies]"));
            e.HasOne(x => x.Library).WithMany(x => x.Books)
                .HasForeignKey(x => x.LibraryId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<Member>(e =>
        {
            e.Property(x => x.FullName).HasMaxLength(150);
            e.Property(x => x.Email).HasMaxLength(254);
            e.HasIndex(x => x.Email).IsUnique();
            e.HasOne(x => x.Library).WithMany(x => x.Members)
                .HasForeignKey(x => x.LibraryId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<Loan>(e =>
        {
            // A member can hold only one active loan of the same book.
            e.HasIndex(x => new { x.BookId, x.MemberId }).IsUnique().HasFilter("[ReturnedAt] IS NULL");
            e.HasOne(x => x.Book).WithMany(x => x.Loans)
                .HasForeignKey(x => x.BookId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Member).WithMany(x => x.Loans)
                .HasForeignKey(x => x.MemberId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
