namespace HospitalAPI.DTOs;

public record PatientDto
{
    public string Pesel { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public int Age { get; set; }

    public bool Sex { get; set; }

    public virtual ICollection<AdmissionDto> Admissions { get; set; } = new List<AdmissionDto>();

    public virtual ICollection<BedAssignmentDto> BedAssignments { get; set; } = new List<BedAssignmentDto>();
}