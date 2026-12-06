using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using backend.Dtos;
using backend.Services;
using System.Security.Claims;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _service;

    public TicketsController(ITicketService service)
    {
        _service = service;
    }

    [Authorize]
    [HttpGet]
    public IActionResult GetAll()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? "";

        var tickets = _service.GetAll(userId, role);
        var response = tickets.Select(MapToResponse);
        return Ok(response);
    }

    [Authorize]
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var ticket = _service.GetById(id);
        if (ticket == null) return NotFound();
        return Ok(MapToResponse(ticket));
    }

    [Authorize(Roles = "Dispatcher")]
    [HttpPost]
    public IActionResult Create([FromBody] CreateTicketRequest request)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var created = _service.Create(request, userId);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, MapToResponse(created));
    }

    [Authorize]
    [HttpPatch("{id}/assignee")]
    public IActionResult Assign(int id, [FromBody] AssignRequest request)
    {
        if (!_service.Assign(id, request.AssigneeUserId)) return NotFound();
        return Ok(new { message = "Исполнитель назначен" });
    }

    [Authorize]
    [HttpPatch("{id}/status")]
    public IActionResult ChangeStatus(int id, [FromBody] StatusRequest request)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? "";

        try
        {
            if (!_service.ChangeStatus(id, request.Status, userId, role)) return NotFound();
            return Ok(new { message = "Статус изменен" });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    private static TicketResponse MapToResponse(backend.Models.Ticket t) => new()
    {
        Id = t.Id,
        Number = t.Number,
        Title = t.Title,
        Description = t.Description,
        EquipmentId = t.EquipmentId,
        Status = t.Status,
        CreatedAt = t.CreatedAt,
        CreatedByUserId = t.CreatedByUserId,
        AssigneeUserId = t.AssigneeUserId
    };
}

public class AssignRequest { public int AssigneeUserId { get; set; } }
public class StatusRequest { public string Status { get; set; } = string.Empty; }