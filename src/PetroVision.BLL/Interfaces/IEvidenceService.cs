namespace PetroVision.BLL.Interfaces;

public interface IEvidenceService
{
    // True when the signed-in user may see this evidence: Manager/Agent for alerts and incidents
    // of their own department, Owner for incidents only.
    Task<bool> CanViewAsync(string evidenceUrl);
}
