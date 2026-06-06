using TicketSystem.Models;

namespace TicketSystem.Handlers
{
    public class BillingSupportHandler : TicketHandlerBase
    {
        public override void Handle(Ticket ticket)
        {
            if (ticket.Type == TicketType.Billing)
            {
                Console.WriteLine(
                    $"[BILLING] The request was handled #{ticket.Id}: {ticket.Title}");
            }
            else
            {
                base.Handle(ticket);
            }
        }
    }
}
