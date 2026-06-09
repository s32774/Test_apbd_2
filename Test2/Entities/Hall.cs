namespace Test2.Entities;
using System.ComponentModel.DataAnnotations;
public class Hall
{
    public int HallId { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = null!;
    public int Capacity { get; set; }

    [MaxLength(50)]
    public string Type { get; set; } = null!;
    
    public ICollection<Screening> Screening { get; set; } = new List<Screening>();
        
}
