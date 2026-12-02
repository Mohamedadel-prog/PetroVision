using Microsoft.Extensions.Options;

namespace PetroVision.API.Services;

// Deletes snapshot folders older than Evidence:RetentionDays (checked every 6 hours).
// The alert/incident rows stay; their evidence link then answers 404.
public class EvidenceCleanupService : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromHours(6);

    private readonly LocalEvidenceStorage _storage;
    private readonly EvidenceOptions _options;
    private readonly ILogger<EvidenceCleanupService> _logger;

    public EvidenceCleanupService(LocalEvidenceStorage storage, IOptions<EvidenceOptions> options,
        ILogger<EvidenceCleanupService> logger)
    {
        _storage = storage;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (_options.RetentionDays <= 0) return;

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var oldestKept = DateTime.UtcNow.Date.AddDays(-_options.RetentionDays).ToString("yyyyMMdd");
                foreach (var folder in Directory.EnumerateDirectories(_storage.Root))
                {
                    var day = Path.GetFileName(folder);
                    if (day.Length == 8 && day.All(char.IsAsciiDigit) && string.CompareOrdinal(day, oldestKept) < 0)
                    {
                        Directory.Delete(folder, recursive: true);
                        _logger.LogInformation("Evidence retention: deleted {Day}", day);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Evidence retention run failed");
            }

            await Task.Delay(Interval, stoppingToken);
        }
    }
}
