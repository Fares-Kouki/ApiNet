using Library.Application.Inventory;
using Library.Application.Inventory.Commands;
using Library.Application.Inventory.Queries;
using Library.WebApi.Security;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.WebApi.Controllers;

[ApiController]
[Route("api/inventory")]
public sealed class InventoryController(ISender sender) : ControllerBase
{
    [HttpGet("books/{bookId:guid}/copies")]
    public async Task<ActionResult<IReadOnlyList<BookCopyDto>>> GetCopiesByBook(Guid bookId)
        => Ok(await sender.Send(new GetCopiesByBookQuery(bookId)));

    [HttpPost("copies")]
    [Authorize(Policy = Policies.LibrarianOrAdmin)]
    public async Task<ActionResult<BookCopyDto>> CreateCopy([FromBody] CreateBookCopyCommand command)
        => Ok(await sender.Send(command));
}
