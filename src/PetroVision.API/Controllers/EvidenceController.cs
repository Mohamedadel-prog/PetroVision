using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetroVision.API.Services;
using PetroVision.BLL.Interfaces;

namespace PetroVision.API.Controllers;

// Detection snapshots. <img> tags cannot send a header, so this route also accepts ?access_token=.
[ApiController]
[Authorize]
[Route("api/[controller]")]
public class EvidenceController : ControllerBase
{
    private readonly IEvidenceStorage _storage;
    private readonly IEvidenceService _evidence;

    public EvidenceController(IEvidenceStorage storage, IEvidenceService evidence)
    {
        _storage = storage;
        _evidence = evidence;
    }

    [HttpGet("{day}/{file}")]
    [ResponseCache(Duration = 86400, Location = ResponseCacheLocation.Client)]
    public async Task<IActionResult> Get(string day, string file)
    {
        if (!LocalEvidenceStorage.IsValid(day, file)) return NotFound();

        // Same answer for "not yours" and "does not exist": no probing of other departments' files.
        if (!await _evidence.CanViewAsync($"{LocalEvidenceStorage.UrlPrefix}{day}/{file}")) return NotFound();

        var stream = _storage.OpenRead(day, file);
        if (stream is null) return NotFound();

        return File(stream, file.EndsWith(".png", StringComparison.Ordinal) ? "image/png" : "image/jpeg");
    }
}
