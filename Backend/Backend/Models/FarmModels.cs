using System.ComponentModel.DataAnnotations;

namespace Backend.Models;

public class Goat
{
    public int Id { get; set; }
    [Required] public string TagNumber { get; set; } = string.Empty;
    public string Gender { get; set; } = "Female";
    public string Breed { get; set; } = "Osmanabadi";
    public string DateOfBirth { get; set; } = string.Empty;
    public string? MotherTagId { get; set; }
    public string Status { get; set; } = "Active";
    public decimal LatestWeightKg { get; set; }
    public int? LatestAdgGrams { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class WeightLog
{
    public int Id { get; set; }
    public int GoatId { get; set; }
    public Goat? Goat { get; set; }
    public string WeighedDate { get; set; } = string.Empty;
    public decimal WeightKg { get; set; }
    public int DaysSinceLastWeighing { get; set; }
    public int AdgGrams { get; set; }
    public string RecordedBy { get; set; } = "You";
    public string? Notes { get; set; }
}

public class HealthRecord
{
    public int Id { get; set; }
    public bool IsWholeHerd { get; set; } = true;
    public string? GoatTagNumber { get; set; }
    public string Target { get; set; } = "Whole Herd";
    public string RecordType { get; set; } = "Deworming";
    public string MedicineName { get; set; } = string.Empty;
    public string DoneDate { get; set; } = string.Empty;
    public string NextDueDate { get; set; } = string.Empty;
    public decimal Cost { get; set; }
    public string RecordedBy { get; set; } = "You";
}

public class BreedingRecord
{
    public int Id { get; set; }
    [Required] public string DoeTag { get; set; } = string.Empty;
    public string? BuckTag { get; set; }
    public string MatingDate { get; set; } = string.Empty;
    public string ExpectedDeliveryDate { get; set; } = string.Empty;
    public string? ActualDeliveryDate { get; set; }
    public int KidsBorn { get; set; }
    public int KidsAlive { get; set; }
}

public class LedgerEntry
{
    public int Id { get; set; }
    public string EntryDate { get; set; } = string.Empty;
    public string EntryType { get; set; } = "Expense"; // Expense or Sale
    public string Category { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string PartnerName { get; set; } = "You"; // You or Mama
    public string? Notes { get; set; }
}
