using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class TicketService : ITicketService
{
    private readonly AppDbContext _context;

    public TicketService(AppDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Ticket> GetAll()
    {
        return _context.Tickets.ToList();
    }

    public Ticket? GetById(int id)
    {
        return _context.Tickets.FirstOrDefault(t => t.Id == id);
    }

    public Ticket Create(CreateTicketRequest request, int userId = 1)
    {
        var lastTicket = _context.Tickets.OrderByDescending(t => t.Id).FirstOrDefault();
        int nextId = (lastTicket?.Id ?? 0) + 1;

        var ticket = new Ticket
        {
            Number = $"REP-{nextId:D3}",
            Title = request.Title,
            Description = request.Description,
            EquipmentId = request.EquipmentId,
            Status = "New",
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = userId,
            AssigneeUserId = null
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

        // ПРАВИЛО: Инженер может менять только СВОЮ заявку
        if (currentRole != "Dispatcher" && ticket.AssigneeUserId != currentUserId)
        {
            throw new UnauthorizedAccessException("Вы не можете менять чужую заявку");
        }

        if (status == "InProgress" && ticket.AssigneeUserId == null)
            throw new InvalidOperationException("Нельзя взять в работу заявку без исполнителя.");

        ticket.Status = status;
        _context.SaveChanges();
        return true;
    }
}