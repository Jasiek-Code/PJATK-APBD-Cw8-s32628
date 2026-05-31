namespace HospitalAPI.DTOs;

public record AssignBedToPatientRequest
(
    DateTime From,
    DateTime? To,
    string BedTypeName,
    string WardName
){}