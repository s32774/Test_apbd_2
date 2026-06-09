namespace Test2.Entities;
using System.ComponentModel.DataAnnotations;
public class Movie
{
    public int MovieId { get; set; }

    [MaxLength(200)]
    public string Title { get; set; } = null!;

    [MaxLength(100)]
    public string Director { get; set; } = null!;
    
    public int DurationMinutes { get; set; }
    
    [MaxLength(50)]
    public string Genre { get; set; } = null!;
    
    public ICollection<Screening> Screening { get; set; } = new List<Screening>();
        
}
