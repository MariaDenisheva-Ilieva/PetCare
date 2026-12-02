using PetCare.Data.Entities;

namespace PetCare.Web.Models;

public class PetMedicalHistoryViewModel
{
    public string PetName { get; init; } = string.Empty;

    public IReadOnlyList<MedicalRecord> Records { get; init; } = [];
}