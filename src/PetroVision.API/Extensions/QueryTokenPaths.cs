using System.Text.RegularExpressions;

namespace PetroVision.API.Extensions;

// Requests that may carry the JWT in ?access_token= (clients that cannot set headers:
// SignalR WebSockets, <img src> for evidence and the live view).
public static partial class QueryTokenPaths
{
    public static bool Allows(PathString path)
        => path.StartsWithSegments("/hubs")
           || path.StartsWithSegments("/api/Evidence", StringComparison.OrdinalIgnoreCase)
           || (path.HasValue && LiveViewPath().IsMatch(path.Value!));

    [GeneratedRegex(@"^/api/Cameras/\d+/live/?$", RegexOptions.IgnoreCase)]
    private static partial Regex LiveViewPath();
}
