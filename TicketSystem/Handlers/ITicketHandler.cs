using TicketSystem.Models;

namespace TicketSystem.Handlers
{
    public interface ITicketHandler
    {
        ITicketHandler SetNext(ITicketHandler next);

        void Handle(Ticket ticket);
    }
}
