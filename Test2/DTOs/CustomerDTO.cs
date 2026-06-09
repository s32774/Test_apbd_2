namespace Test2.DTOs;

public class CustomerDTO
{
        public int CustomerId { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        
        public List<TicketDTO> Tickets { get; set; } = new List<TicketDTO>();
    }
