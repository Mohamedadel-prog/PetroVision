namespace PetroVision.API.Extensions;

// Requests that may carry the JWT in ?access_token= (clients that cannot set headers).
public static class QueryTokenPaths
{
    public static bool Allows(PathString path)
        => path.StartsWithSegments("/hubs")
           || path.StartsWithSegments("/api/Evidence", StringComparison.OrdinalIgnoreCase);
}
