using System.Security.Claims;

namespace IbnSina.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int GetUserId(this ClaimsPrincipal user)
    {
        // Read the standard "sub" claim (fallback to NameIdentifier just in case)
        string? value = user.FindFirstValue("sub")
            ?? user.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(value, out int id))
            throw new InvalidOperationException("The token has no valid user id.");

        return id;
    }
}
