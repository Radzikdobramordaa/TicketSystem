using TicketSystem.Handlers;
using TicketSystem.Models;

internal class Program
{
    private static void Main(string[] args)
    {
        var technicalHandler = new TechnicalSupportHandler();
        var billingHandler = new BillingSupportHandler();
        var generalHandler = new GeneralInquiryHandler();

        technicalHandler
            .SetNext(billingHandler)
            .SetNext(generalHandler);

        List<Ticket> tickets = new()
            {
                new Ticket(
                    1,
                    "Błąd logowania",
                    "Nie mogę zalogować się do systemu.",
                    TicketType.Technical),

                new Ticket(
                    2,
                    "Nieprawidłowa faktura",
                    "Kwota na fakturze jest błędna.",
                    TicketType.Billing),

                new Ticket(
                    3,
                    "Godziny pracy supportu",
                    "W jakich godzinach działa pomoc techniczna?",
                    TicketType.General),

                new Ticket(
                    4,
                    "Awaria aplikacji",
                    "Program zamyka się po uruchomieniu.",
                    TicketType.Technical)
            };

        Console.WriteLine("---SYSTEM-OBSŁUGI-ZGŁOSZEŃ---\n");

        foreach (var ticket in tickets)
        {
            technicalHandler.Handle(ticket);
        }

        Console.WriteLine("\n---SYSTEM-OBSŁUGI-ZGŁOSZEŃ---");

        Console.ReadKey();
    }
}