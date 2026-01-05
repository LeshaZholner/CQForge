using CQForge.Abstractions;

namespace CQForge.Console.Tickets.CreateTicket;

public class CreateTicketCommandHandler : ICommandHandler<CreateTicketCommand, Guid>
{
    public async ValueTask<Guid> Handle(CreateTicketCommand command, CancellationToken cancellationToken)
    {
        await Task.Delay(1000, cancellationToken);
        return Guid.NewGuid();
    }
}
