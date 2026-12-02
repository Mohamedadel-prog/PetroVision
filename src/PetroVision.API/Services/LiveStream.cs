namespace PetroVision.API.Services;

public static class LiveStream
{
    // HttpClient used to relay AI live streams: no timeout (the response never "ends"),
    // but a short connect timeout so a dead engine answers 502 quickly.
    public const string HttpClientName = "ai-live-stream";

    public static IServiceCollection AddLiveStreamRelay(this IServiceCollection services)
    {
        services.AddHttpClient(HttpClientName, c => c.Timeout = Timeout.InfiniteTimeSpan)
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler { ConnectTimeout = TimeSpan.FromSeconds(5) });
        return services;
    }
}
