using Library.Application.Authors;
using Library.Application.Authors.Commands;
using Library.Application.Authors.Queries;
using Library.Application.Common.Models;
using Library.WebApi.Security;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.WebApi.Controllers;

[ApiController]
[Route("api/authors")]
public sealed class AuthorsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<AuthorDto>>> Search([FromQuery] string? q, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        => Ok(await sender.Send(new SearchAuthorsQuery(q, page, pageSize)));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AuthorDto>> Get(Guid id)
        => Ok(await sender.Send(new GetAuthorByIdQuery(id)));

    [HttpPost]
    [Authorize(Policy = Policies.LibrarianOrAdmin)]
    public async Task<ActionResult<AuthorDto>> Create([FromBody] CreateAuthorCommand command)
    {
        var created = await sender.Send(command);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }
}
