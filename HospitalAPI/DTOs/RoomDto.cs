namespace HospitalAPI.DTOs;

public record RoomDto(
    string Id,

    bool HasTv,

    WardDto Ward
){}