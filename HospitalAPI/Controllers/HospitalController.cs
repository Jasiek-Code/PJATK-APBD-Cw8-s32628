using HospitalAPI.DTOs;
using HospitalAPI.Exceptions;
using HospitalAPI.Service;
using Microsoft.AspNetCore.Mvc;

namespace HospitalAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HospitalController(IDbService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAsync([FromQuery] string? search, CancellationToken ct)
    {
        try
        {
            return Ok(await service.GetPatientInfoAsync(search, ct));
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }

    [HttpPost("{pesel}/bedassignments")]
    public async Task<IActionResult> AddBedAssignmentsAsync([FromRoute] string pesel, [FromBody] AssignBedToPatientRequest request, CancellationToken ct)
    {
        try
        {
            var assignmentId = await service.AssignBedToPatientAsync(pesel, request, ct);

            return CreatedAtAction(nameof(GetAssignment), new { pesel = pesel, assignmentId = assignmentId }, 
                request);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
    
    [HttpGet("{pesel}/bedassignments/{assignmentId}")]
    public async Task<IActionResult> GetAssignment(string pesel, int assignmentId)
    {
        return Ok($"Szczegóły przypisania {assignmentId} dla pacjenta {pesel}");
    }
}