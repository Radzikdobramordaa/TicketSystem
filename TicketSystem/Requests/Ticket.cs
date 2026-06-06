namespace TicketSystem.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public TicketType Type { get; set; }

        public Ticket(int id, string title, string description, TicketType type)
        {
            Id = id;
            Title = title;
            Description = description;
            Type = type;
        }
    }
}