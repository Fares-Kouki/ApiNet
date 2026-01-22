using Library.Application.Books;
using Library.Application.Books.Commands;
using Library.Application.Books.Queries;
using Library.Application.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.WebApi.Controllers;

[ApiController]
[Route("api/books")]
public sealed class BooksController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<BookDto>>> Search([FromQuery] string? q, [FromQuery] Guid? authorId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        => Ok(await sender.Send(new SearchBooksQuery(q, authorId, page, pageSize)));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BookDto>> Get(Guid id)
        => Ok(await sender.Send(new GetBookByIdQuery(id)));

    [HttpPost]
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<ActionResult<BookDto>> Create([FromBody] CreateBookCommand command)
    {
        var created = await sender.Send(command);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }
}
