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
        return _context.Tickets
            .Include(t => t.Equipment)
            .Include(t => t.Status)
            .Include(t => t.Assignee)
            .ToList();
    }

    public Ticket? GetById(int id)
    {
        return _context.Tickets
            .Include(t => t.Equipment)
            .Include(t => t.Status)
            .Include(t => t.Assignee)
            .FirstOrDefault(t => t.Id == id);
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
            StatusId = 1, // 1 = Новая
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

    public bool ChangeStatus(int id, string statusCode, int currentUserId, string currentRole)
    {
        var ticket = _context.Tickets.Include(t => t.Status).FirstOrDefault(t => t.Id == id);
        if (ticket == null) return false;

        var status = _context.RequestStatuses.FirstOrDefault(s => s.Code == statusCode);
        if (status == null) return false;

        if (currentRole != "Dispatcher" && ticket.AssigneeUserId != currentUserId)
        {
            throw new UnauthorizedAccessException("Вы не можете менять чужую заявку");
        }

        ticket.StatusId = status.Id;
        _context.SaveChanges();
        return true;
    }
}