namespace HospitalAPI.DTOs;

public record BedDto
(
    int Id,

    BedTypeDto BedType,

    RoomDto Room
){}