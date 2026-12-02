using System.ComponentModel.DataAnnotations;
using PetroVision.DAL.Enums;

namespace PetroVision.BLL.DTOs;

// Sent by the AI service
public class DetectionDto
{
    [Range(1, int.MaxValue)]
    public int CameraId { get; set; }

    [EnumDataType(typeof(DetectionType))]
    public DetectionType Type { get; set; }

    [Range(0, 1)]
    public double Confidence { get; set; }

    [StringLength(500)]
    public string? EvidenceUrl { get; set; }

    [StringLength(250)]
    public string? Reason { get; set; }

    // Optional: the AI tracker's id for the worker (PPE). With it, the cooldown is per worker,
    // so two different workers on the same camera both raise an alert.
    [Range(0, int.MaxValue)]
    public int? TrackId { get; set; }
}

public class HeartbeatDto
{
    [Range(1, int.MaxValue)]
    public int CameraId { get; set; }

    public bool IsOnline { get; set; } = true;

    // Optional: frames per second the AI engine is processing for this camera.
    [Range(0, 1000)]
    public double? Fps { get; set; }
}

// What the AI engine needs to know about its camera (GET /api/Detections/config/{cameraId}).
public class AiCameraConfigDto
{
    public int CameraId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string StreamUrl { get; set; } = string.Empty;
    public bool IsMuted { get; set; }
    public List<AiModelConfigDto> Models { get; set; } = new();
}

public class AiModelConfigDto
{
    public DetectionType Type { get; set; }
    public bool IsEnabled { get; set; }
    public double ConfidenceThreshold { get; set; }
    public int CooldownMinutes { get; set; }
}

public enum DetectionOutcome
{
    AlertCreated,
    IncidentCreated,
    IgnoredModelDisabled,
    IgnoredLowConfidence,
    IgnoredDuplicate
}

public class DetectionResultDto
{
    public DetectionOutcome Outcome { get; set; }
    public int? Id { get; set; }
}
