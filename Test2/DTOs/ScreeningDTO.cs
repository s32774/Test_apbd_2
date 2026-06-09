namespace Test2.DTOs;

public class ScreeningDTO
{
    public int ScreeningId { get; set; }
    public DateTime? ScreeningDate { get; set; } = null!;
    public int AvailableSeats { get; set; }
    
    public decimal TicketPrice { get; set; }
    
}