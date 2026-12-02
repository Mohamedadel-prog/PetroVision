namespace PetroVision.API.Services;

public class EvidenceOptions
{
    public const string SectionName = "Evidence";

    // Folder for snapshots; relative paths are under the API content root.
    public string Path { get; set; } = "evidence";

    // Files older than this are deleted by EvidenceCleanupService (0 = keep forever).
    public int RetentionDays { get; set; } = 30;

    public long MaxBytes { get; set; } = 5 * 1024 * 1024;
}
