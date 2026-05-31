namespace HospitalAPI.DTOs;

public record PatientResponse
(
    string Pesel,

    string FirstName,

    string LastName,

    int Age,

    bool Sex,

    IEnumerable<AdmissionDto> Admissions,

    IEnumerable<BedAssignmentDto> BedAssignments
){}