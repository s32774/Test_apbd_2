namespace Test2.DTOs;

public class HallDTO
{
    public int HallId { get; set; }
    public string Name { get; set; } = null!;
    public int Capacity { get; set; }
    public string Type { get; set; } = null!;
    public List<ScreeningDTO> Screenings { get; set; } = new List<ScreeningDTO>();

}