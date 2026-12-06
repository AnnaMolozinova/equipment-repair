using backend.Data;
using backend.Dtos;
using backend.Models;

namespace backend.Services;

public class TicketService : ITicketService
{
    private readonly AppDbContext _context;

    public TicketService(AppDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Ticket> GetAll(int currentUserId, string currentRole)
    {
        var query = _context.Tickets.AsQueryable();

        // Инженер видит только свои заявки
        if (currentRole == "Engineer")
        {
            query = query.Where(t => t.AssigneeUserId == currentUserId);
        }

        return query.ToList();
    }

    public Ticket? GetById(int id) => _context.Tickets.FirstOrDefault(t => t.Id == id);

    public Ticket Create(CreateTicketRequest request, int userId)
    {
        var ticket = new Ticket
        {
            Number = $"REP-{DateTime.UtcNow.Ticks.ToString().Substring(10)}", // Простой уникальный номер
            Title = request.Title,
            Description = request.Description,
            EquipmentId = request.EquipmentId,
            Status = "New",
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = userId
        };
        _context.Tickets.Add(ticket);
        _context.SaveChanges();
        return ticket;
    }

    public bool Assign(int id, int assigneeUserId)
    {
        var ticket = _context.Tickets.FirstOrDefault(t => t.Id == id);
        if (ticket == null) return false;
        ticket.AssigneeUserId = assigneeUserId;
        _context.SaveChanges();
        return true;
    }

    public bool ChangeStatus(int id, string status, int currentUserId, string currentRole)
    {
        var ticket = _context.Tickets.FirstOrDefault(t => t.Id == id);
        if (ticket == null) return false;

        if (currentRole != "Dispatcher" && ticket.AssigneeUserId != currentUserId)
            throw new UnauthorizedAccessException("Вы не можете менять чужую заявку");

        ticket.Status = status;
        _context.SaveChanges();
        return true;
    }
}