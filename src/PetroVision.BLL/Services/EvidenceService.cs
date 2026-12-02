using Microsoft.EntityFrameworkCore;
using PetroVision.BLL.Interfaces;
using PetroVision.DAL.Context;

namespace PetroVision.BLL.Services;

public class EvidenceService : IEvidenceService
{
    private readonly PetroVisionDbContext _db;
    private readonly ICurrentUser _user;

    public EvidenceService(PetroVisionDbContext db, ICurrentUser user)
    {
        _db = db;
        _user = user;
    }

    public async Task<bool> CanViewAsync(string evidenceUrl)
    {
        if (_user.Role == "Owner")
            return await _db.Incidents.AnyAsync(i => i.EvidenceUrl == evidenceUrl);

        if (_user.DepartmentId is not int departmentId)
            return false;

        return await _db.Alerts.AnyAsync(a => a.EvidenceUrl == evidenceUrl && a.Camera.DepartmentId == departmentId)
               || await _db.Incidents.AnyAsync(i => i.EvidenceUrl == evidenceUrl && i.Camera.DepartmentId == departmentId);
    }
}
