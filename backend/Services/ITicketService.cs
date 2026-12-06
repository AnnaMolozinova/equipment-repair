using backend.Dtos;
using backend.Models;

namespace backend.Services;

public interface ITicketService
{
    IEnumerable<Ticket> GetAll(int currentUserId, string currentRole);
    Ticket? GetById(int id);
    Ticket Create(CreateTicketRequest request, int userId);
    bool Assign(int id, int assigneeUserId);
    bool ChangeStatus(int id, string status, int currentUserId, string currentRole);
}