using LibraryManagement.Dtos;
using LibraryManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers;

/// <summary>Endpoints for libraries.</summary>
[Route("api/libraries")]
public class LibrariesController(ILibraryService s) : CrudController<LibraryRequest, LibraryResponse>(s);
