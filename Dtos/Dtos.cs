using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Dtos;

public record LibraryRequest(
    [Required, StringLength(150)] string Name,
    [Required, StringLength(300)] string Address);
public record LibraryResponse(int Id, string Name, string Address);

public record BookRequest(
    [Range(1, int.MaxValue)] int LibraryId,
    [Required, StringLength(200)] string Title,
    [Required, StringLength(150)] string Author,
    [Required, StringLength(20)] string Isbn,
    [Range(0, 10000)] int TotalCopies);
public record BookResponse(int Id, int LibraryId, string Title, string Author, string Isbn,
    int TotalCopies, int AvailableCopies);

public record MemberRequest(
    [Range(1, int.MaxValue)] int LibraryId,
    [Required, StringLength(150)] string FullName,
    [Required, EmailAddress, StringLength(254)] string Email,
    bool IsActive = true);
public record MemberResponse(int Id, int LibraryId, string FullName, string Email, bool IsActive);

public record BorrowRequest(
    [Range(1, int.MaxValue)] int BookId,
    [Range(1, int.MaxValue)] int MemberId,
    [Range(1, 60)] int Days = 14);
public record LoanResponse(int Id, int BookId, string BookTitle, int MemberId, string MemberName,
    DateTime BorrowedAt, DateTime DueAt, DateTime? ReturnedAt);

public record PageQuery(
    string? Search = null,
    [Range(1, 100000)] int Page = 1,
    [Range(1, 100)] int PageSize = 20);
