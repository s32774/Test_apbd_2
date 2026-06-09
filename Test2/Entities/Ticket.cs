namespace Test2.Entities;
using System.ComponentModel.DataAnnotations;
public class Ticket
{
    
        [MaxLength(10)]
        public string FirstName { get; set; } = null!;
        public DateTime CreatedAt { get; set; }

        public DateTime? PurchasedAt { get; set; }

        //FK
        public int ScreeningId { get; set; }
        public Screening Screening { get; set; } = null!;

        //FK
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;
    }

