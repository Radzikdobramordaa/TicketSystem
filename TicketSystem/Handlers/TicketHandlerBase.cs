using TicketSystem.Models;

namespace TicketSystem.Handlers
{
    public abstract class TicketHandlerBase : ITicketHandler
    {
        private ITicketHandler _nextHandler;

        public ITicketHandler SetNext(ITicketHandler next)
        {
            _nextHandler = next;
            return next;
        }

        public virtual void Handle(Ticket ticket)
        {
            if (_nextHandler != null)
            {
                _nextHandler.Handle(ticket);
            }
            else
            {
                Console.WriteLine(
                    $"No handler for the report #{ticket.Id}: {ticket.Title}");
            }
        }
    }
}
