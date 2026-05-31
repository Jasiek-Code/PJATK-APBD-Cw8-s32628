using HospitalAPI.DTOs;

namespace HospitalAPI.Service;

public interface IDbService
{
    public Task<ICollection<PatientResponse>> GetPatientInfoAsync(string? search, CancellationToken cancellationToken);
    public Task<int> AssignBedToPatientAsync(string pesel, AssignBedToPatientRequest request, CancellationToken cancellationToken);
}