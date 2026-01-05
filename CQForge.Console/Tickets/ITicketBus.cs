using CQForge.Abstractions;
using CQForge.Console.Tickets.CreateTicket;
using CQForge.Console.Tickets.GetTicketDetails;

namespace CQForge.Console.Tickets;

[CQBus]
public interface ITicketBus
{
    [Handler(typeof(CreateTicketCommandHandler))]
    ValueTask<Guid> CreateTicket(CreateTicketCommand command, CancellationToken cancellationToken);

    [Handler(typeof(GetTicketDetailsQueryHandler))]
    ValueTask<GetTicketDetailsDto> GetTicketDetails(GetTicketDetailsQuery query, CancellationToken cancellationToken);
}
