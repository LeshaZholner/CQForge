using CQForge.Abstractions;

namespace CQForge.Console.Tickets.GetTicketDetails;

public record GetTicketDetailsQuery(Guid Id) : IQuery<GetTicketDetailsDto>;
