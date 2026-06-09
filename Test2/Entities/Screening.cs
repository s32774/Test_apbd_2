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
    
    public DateTime? ScreeningDate { get; set; } = null!;
    public int AvailableSeats { get; set; }
    
    public decimal TicketPrice { get; set; }
    
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
        
}