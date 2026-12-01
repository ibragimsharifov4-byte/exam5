namespace Application.DTOs.RoomDtos;

public class CreateRoomDto
{
    public string Name { get; set; } = null!;
    public bool IsActive { get; set; }
}
