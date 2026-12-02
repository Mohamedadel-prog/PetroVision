namespace PetroVision.DAL.Enums;

// Stored as int: only append new values.
// PPE and Smoke create alerts (Smoke = early fire warning); Fall and Fire create incidents.
public enum DetectionType { PPE = 1, Fall = 2, Fire = 3, Smoke = 4 }
