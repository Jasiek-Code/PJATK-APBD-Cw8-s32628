using HospitalAPI.Data;
using HospitalAPI.DTOs;
using HospitalAPI.Exceptions;
using HospitalAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalAPI.Service;

public class DbService(HospitalDbContext ctx) : IDbService
{
    public async Task<ICollection<PatientResponse>> GetPatientInfoAsync(string? search, CancellationToken cancellationToken)
    {
        var patients = await ctx.Patients
            .Where(e => search == null || e.FirstName.Contains(search) || e.LastName.Contains(search))
            .Select(e => new PatientResponse(
                    e.Pesel,
                    e.FirstName,
                    e.LastName,
                    e.Age,
                    e.Sex,
                    e.Admissions.Select(ad => new AdmissionDto
                        (
                            ad.Id,
                            ad.AdmissionDate,
                            ad.DischargeDate,
                            new WardDto(
                                ad.Ward.Id,
                                ad.Ward.Name,
                                ad.Ward.Description
                            )
                        )
                    ),
                    e.BedAssignments.Select(ba => new BedAssignmentDto
                    (
                        ba.Id,
                        ba.From,
                        ba.To,
                        new BedDto(
                            ba.Bed.Id,
                            new BedTypeDto(
                                ba.Bed.BedType.Id,
                                ba.Bed.BedType.Name,
                                ba.Bed.BedType.Description),
                            new RoomDto(
                                ba.Bed.Room.Id,
                                ba.Bed.Room.HasTv,
                                new WardDto(
                                    ba.Bed.Room.Ward.Id,
                                    ba.Bed.Room.Ward.Name,
                                    ba.Bed.Room.Ward.Description
                                )
                            )
                        )
                    ))
                )
            ).ToListAsync(cancellationToken);

        return patients.Count == 0 ? throw new NotFoundException("Nie znaleziono Pacjenta") : patients;
    }

    public async Task<int> AssignBedToPatientAsync(string pesel, AssignBedToPatientRequest request, CancellationToken cancellationToken)
    {
        await using var transaction = await ctx.Database.BeginTransactionAsync(cancellationToken);
    
        try 
        {
            var patientExists = await ctx.Patients.AnyAsync(e => e.Pesel == pesel, cancellationToken);
            if (!patientExists) 
                throw new NotFoundException("Nie znaleziono Pacjenta o podanym peselu.");
            
            var availableBed = await ctx.Beds
                .Where(b => b.BedType.Name == request.BedTypeName && b.Room.Ward.Name == request.WardName)
                .Where(b => !b.BedAssignments.Any(ba => 
                    ba.From < request.To && 
                    (ba.To == null || ba.To > request.From)
                ))
                .FirstOrDefaultAsync(cancellationToken);
        
            if (availableBed == null)
                throw new NotFoundException("Brak wolnych łóżek");

            var newAssignment = new BedAssignment
            {
                PatientPesel = pesel, 
                BedId = availableBed.Id,
                From = request.From,
                To = request.To
            };

            ctx.BedAssignments.Add(newAssignment);
            
            await ctx.SaveChangesAsync(cancellationToken);
            
            await transaction.CommitAsync(cancellationToken);
            
            return newAssignment.Id;
        }
        catch (Exception)
        {
            throw;
        }
    }
}