namespace PetroVision.BLL.Interfaces;

// Where detection snapshots are kept. The API implements it on the local disk;
// a cloud bucket (OBS / S3 / Azure Blob) can replace it without touching the BLL.
public interface IEvidenceStorage
{
    // Saves the image and returns the public URL to store in Alert/Incident.EvidenceUrl
    // ("/api/Evidence/{day}/{file}").
    Task<string> SaveAsync(Stream content, string extension, int cameraId, CancellationToken ct = default);

    // null when the file does not exist (never saved, or removed by the retention job).
    Stream? OpenRead(string day, string file);

    void Delete(string evidenceUrl);
}
