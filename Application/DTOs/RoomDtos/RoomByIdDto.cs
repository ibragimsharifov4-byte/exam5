namespace Application.DTOs.RoomDtos;

public class RoomByIdDto
{

    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public bool IsActive { get; set; }
}
