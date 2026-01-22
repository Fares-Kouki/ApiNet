using Library.Application.Common.Models;
using Library.Application.Loans;
using Library.Application.Loans.Commands;
using Library.Application.Loans.Queries;
using Library.Domain.Loans;
using Library.WebApi.Security;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.WebApi.Controllers;

[ApiController]
[Route("api/loans")]
public sealed class LoansController(ISender sender) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = Policies.LibrarianOrAdmin)]
    public async Task<ActionResult<PagedResult<LoanDto>>> List([FromQuery] string? memberUserId, [FromQuery] LoanStatus? status, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        => Ok(await sender.Send(new GetLoansQuery(memberUserId, status, page, pageSize)));

    [HttpPost]
    [Authorize(Policy = Policies.LibrarianOrAdmin)]
    public async Task<ActionResult<LoanDto>> LoanCopy([FromBody] LoanBookCopyCommand command)
        => Ok(await sender.Send(command));

    [HttpPost("{loanId:guid}/return")]
    [Authorize(Policy = Policies.LibrarianOrAdmin)]
    public async Task<ActionResult> Return(Guid loanId)
    {
        await sender.Send(new ReturnLoanCommand(loanId));
        return NoContent();
    }
}
