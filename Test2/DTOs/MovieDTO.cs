namespace Test2.DTOs;

public class MovieDTO
{
    public int MovieId { get; set; }

    public string Title { get; set; } = null!;
    public string Director { get; set; } = null!;
    public int DurationMinutes { get; set; }
    public string Genre { get; set; } = null!;
    public List<ScreeningDTO> Screenings { get; set; } = new List<ScreeningDTO>();

}