namespace backend.Models;

public class Ticket
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public int EquipmentId { get; set; }
    public Equipment? Equipment { get; set; }

    public int StatusId { get; set; }
    public RequestStatus? Status { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int CreatedByUserId { get; set; }
    public User? CreatedBy { get; set; }
    public int? AssigneeUserId { get; set; }
    public User? Assignee { get; set; }
}