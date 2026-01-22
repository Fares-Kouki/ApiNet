using FluentValidation;
using Library.Application.Common.Abstractions;
using Library.Domain.Authors;
using MediatR;

namespace Library.Application.Authors.Commands;

public sealed record CreateAuthorCommand(string FullName) : IRequest<AuthorDto>;

public sealed class CreateAuthorCommandValidator : AbstractValidator<CreateAuthorCommand>
{
    public CreateAuthorCommandValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(200);
    }
}

public sealed class CreateAuthorCommandHandler(ILibraryDbContext db) : IRequestHandler<CreateAuthorCommand, AuthorDto>
{
    public async Task<AuthorDto> Handle(CreateAuthorCommand request, CancellationToken cancellationToken)
    {
        var author = new Author(Guid.NewGuid(), request.FullName.Trim());
        db.Authors.Add(author);
        await db.SaveChangesAsync(cancellationToken);
        return new AuthorDto(author.Id, author.FullName);
    }
}
