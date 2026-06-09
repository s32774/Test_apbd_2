namespace Test2.Entities;
using System.ComponentModel.DataAnnotations;
public class Screening
{
  
    public int ScreeningId { get; set; }

    //FK
    public int HallId { get; set; }
    public Hall Hall { get; set; } = null!;

    //FK
    public int MovieId { get; set; }
    public Movie Movie { get; set; } = null!;
    
    public DateTime? AvailableSeats { get; set; } = null!;
    public decimal TicketPrice { get; set; }
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
        
}