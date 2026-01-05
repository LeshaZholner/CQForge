using CQForge.Abstractions;

namespace CQForge.Console.Tickets.CreateTicket;

public record CreateTicketCommand(string Title, string Description) : ICommand<Guid>;
