using backend.Dtos;
using backend.Models;

namespace backend.Services;

public interface ITicketService
{
    IEnumerable<Ticket> GetAll(); // Оставляем без параметров (у нас фильтрация на фронтенде)
    Ticket? GetById(int id);
    Ticket Create(CreateTicketRequest request, int userId = 1);
    bool Assign(int id, int assigneeUserId);
    bool ChangeStatus(int id, string statusCode, int currentUserId, string currentRole);
}