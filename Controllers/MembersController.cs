using LibraryManagement.Dtos;
using LibraryManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers;

/// <summary>Endpoints for members.</summary>
[Route("api/members")]
public class MembersController(IMemberService s) : CrudController<MemberRequest, MemberResponse>(s);
