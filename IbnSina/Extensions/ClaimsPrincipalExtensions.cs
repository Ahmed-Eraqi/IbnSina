using System.Security.Claims;

namespace IbnSina.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int GetUserId(this ClaimsPrincipal user)
    {
        string? value = user.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(value, out int id))
            throw new InvalidOperationException("The token has no valid user id.");

        return id;
    }
}
