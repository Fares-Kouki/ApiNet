using System.Security.Claims;
using Library.Application.Common.Abstractions;

namespace Library.WebApi.Security;

public sealed class HttpUserContext(IHttpContextAccessor accessor) : IUserContext
{
    public string? UserId => accessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

    public bool IsInRole(string role) => accessor.HttpContext?.User?.IsInRole(role) ?? false;
}
