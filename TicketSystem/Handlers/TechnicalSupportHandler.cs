using TicketSystem.Models;

namespace TicketSystem.Handlers
{
    public class TechnicalSupportHandler : TicketHandlerBase
    {
        public override void Handle(Ticket ticket)
        {
            if (ticket.Type == TicketType.Technical)
            {
                Console.WriteLine(
                    $"[TECHNICAL] The request was handled #{ticket.Id}: {ticket.Title}");
            }
            else
            {
                base.Handle(ticket);
            }
        }
    }
}
