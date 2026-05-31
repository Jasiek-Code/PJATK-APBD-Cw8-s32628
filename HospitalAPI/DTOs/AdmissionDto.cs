namespace HospitalAPI.DTOs;

public record AdmissionDto
(
    int Id,

    DateTime AdmissionDate,

    DateTime? DischargeDate,

    WardDto Ward
){}