using Library.Application.Common.Abstractions;
using Library.Application.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Library.Application.Authors.Queries;

public sealed record GetAuthorByIdQuery(Guid Id) : IRequest<AuthorDto>;

public sealed class GetAuthorByIdQueryHandler(ILibraryDbContext db) : IRequestHandler<GetAuthorByIdQuery, AuthorDto>
{
    public async Task<AuthorDto> Handle(GetAuthorByIdQuery request, CancellationToken cancellationToken)
    {
        var author = await db.Authors.AsNoTracking().FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);
        if (author is null) throw NotFoundException.For("Author", request.Id);
        return new AuthorDto(author.Id, author.FullName);
    }
}
