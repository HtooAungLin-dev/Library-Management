using LibraryManagement.Dtos;
using LibraryManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers;

/// <summary>Borrowing and returning books.</summary>
[ApiController, Route("api/loans")]
public class LoansController(ILoanService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<LoanResponse>>> GetAll(
        [FromQuery] PageQuery query, CancellationToken cancellationToken, [FromQuery] bool activeOnly = false)
        => await service.GetAllAsync(activeOnly, query, cancellationToken);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<LoanResponse>> GetById(int id, CancellationToken cancellationToken)
        => await service.GetAsync(id, cancellationToken);

    [HttpPost]
    public async Task<ActionResult<LoanResponse>> Borrow(BorrowRequest request, CancellationToken cancellationToken)
    {
        var loan = await service.BorrowAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = loan.Id }, loan);
    }

    [HttpPost("{id:int}/return")]
    public async Task<ActionResult<LoanResponse>> Return(int id, CancellationToken cancellationToken)
        => await service.ReturnAsync(id, cancellationToken);
}
