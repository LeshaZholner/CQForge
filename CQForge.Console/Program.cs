// See https://aka.ms/new-console-template for more information
using CQForge.Console.Tickets;
using CQForge.Console.Tickets.CreateTicket;

Console.WriteLine("Hello, World!");
var bus = new ITicketBusImplementation();

var result = await bus.CreateTicket(new CreateTicketCommand("New Ticket", "Qwerty!"), CancellationToken.None);
var details = await bus.GetTicketDetails(new CQForge.Console.Tickets.GetTicketDetails.GetTicketDetailsQuery(Guid.NewGuid()), CancellationToken.None);


Console.WriteLine(result);
Console.WriteLine(details);

Console.ReadLine();