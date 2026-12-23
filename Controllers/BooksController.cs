using LibraryManagement.Dtos;
using LibraryManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers;

/// <summary>Endpoints for books.</summary>
[Route("api/books")]
public class BooksController(IBookService s) : CrudController<BookRequest, BookResponse>(s);
