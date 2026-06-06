using TicketSystem.Models;

namespace TicketSystem.Handlers
{
    public class GeneralInquiryHandler : TicketHandlerBase
    {
        public override void Handle(Ticket ticket)
        {
            if (ticket.Type == TicketType.General)
            {
                Console.WriteLine(
                    $"[GENERAL] The request was handled #{ticket.Id}: {ticket.Title}");
            }
            else
            {
                base.Handle(ticket);
            }
        }
    }
}
