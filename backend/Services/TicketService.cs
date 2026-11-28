using backend.Dtos;
using backend.Models;

namespace backend.Services;

public class TicketService : ITicketService
{
    private readonly List<Ticket> _tickets = new();
    private int _nextId = 1;
    private readonly object _lock = new object(); // Защита от гонки данных

    public IEnumerable<Ticket> GetAll()
    {
        lock (_lock) { return _tickets.ToList(); }
    }

    public Ticket? GetById(int id)
    {
        lock (_lock) { return _tickets.FirstOrDefault(t => t.Id == id); }
    }

    public Ticket Create(CreateTicketRequest request, int userId = 1)
    {
        lock (_lock)
        {
            var ticket = new Ticket
            {
                Id = _nextId,
                Number = $"REP-{_nextId:D3}",
                Title = request.Title,
                Description = request.Description,
                EquipmentId = request.EquipmentId,
                Status = "New",
                CreatedAt = DateTime.UtcNow,
                CreatedByUserId = userId,
                AssigneeUserId = null
            };

            _tickets.Add(ticket);
            _nextId++;
            return ticket;
        }
    }

    public bool Assign(int id, int assigneeUserId)
    {
        lock (_lock)
        {
            var ticket = _tickets.FirstOrDefault(t => t.Id == id);
            if (ticket == null) return false;
            ticket.AssigneeUserId = assigneeUserId;
            return true;
        }
    }

    public bool ChangeStatus(int id, string status)
    {
        lock (_lock)
        {
            var ticket = _tickets.FirstOrDefault(t => t.Id == id);
            if (ticket == null) return false;
            if (status == "InProgress" && ticket.AssigneeUserId == null)
                throw new InvalidOperationException("Нельзя взять в работу заявку без исполнителя.");
            ticket.Status = status;
            return true;
        }
    }
}