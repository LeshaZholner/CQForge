using CQForge.Abstractions;

namespace CQForge.Console.Tickets.GetTicketDetails;

public class GetTicketDetailsQueryHandler : IQueryHandler<GetTicketDetailsQuery, GetTicketDetailsDto>
{
    public async ValueTask<GetTicketDetailsDto> Handle(GetTicketDetailsQuery query, CancellationToken cancellationToken)
    {
        await Task.Delay(1000, cancellationToken);
        return new GetTicketDetailsDto(query.Id, "Title", "Description.");
    }
}
