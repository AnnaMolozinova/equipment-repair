using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using backend.Dtos;
using backend.Services;
using backend.Models;
using System.Security.Claims;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _service;
    private readonly ILogger<TicketsController> _logger;

    public TicketsController(ITicketService service, ILogger<TicketsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var tickets = _service.GetAll();
        var response = tickets.Select(t => new TicketResponse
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
        });
        return Ok(response);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var ticket = _service.GetById(id);
        if (ticket == null) return NotFound(new { message = "Заявка не найдена" });

        var response = new TicketResponse
        {
            Id = ticket.Id,
            Number = ticket.Number,
            Title = ticket.Title,
            Description = ticket.Description,
            EquipmentId = ticket.EquipmentId,
            Status = ticket.Status,
            CreatedAt = ticket.CreatedAt,
            CreatedByUserId = ticket.CreatedByUserId,
            AssigneeUserId = ticket.AssigneeUserId
        };
        return Ok(response);
    }

    // ТОЛЬКО ДИСПЕТЧЕР МОЖЕТ СОЗДАВАТЬ
    [Authorize(Roles = "Dispatcher")]
    [HttpPost]
    public IActionResult Create([FromBody] CreateTicketRequest request)
    {
        try
        {
            var created = _service.Create(request, 1); // userId=1 (пока временно)
            var response = new TicketResponse
            {
                Id = created.Id,
                Number = created.Number,
                Title = created.Title,
                Description = created.Description,
                EquipmentId = created.EquipmentId,
                Status = created.Status,
                CreatedAt = created.CreatedAt,
                CreatedByUserId = created.CreatedByUserId,
                AssigneeUserId = created.AssigneeUserId
            };
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CreateTicket failed");
            return Problem(statusCode: 500, title: "Не удалось обработать запрос");
        }
    }

    [Authorize]
    [HttpPatch("{id}/assignee")]
    public IActionResult Assign(int id, [FromBody] AssignRequest request)
    {
        if (!_service.Assign(id, request.AssigneeUserId)) return NotFound(new { message = "Заявка не найдена" });
        return Ok(new { message = "Исполнитель назначен" });
    }

    [Authorize]
    [HttpPatch("{id}/status")]
    public IActionResult ChangeStatus(int id, [FromBody] StatusRequest request)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;

        if (userIdClaim == null) return Unauthorized();

        int currentUserId = int.Parse(userIdClaim);
        string currentRole = roleClaim ?? "";

        try
        {
            if (!_service.ChangeStatus(id, request.Status, currentUserId, currentRole))
                return NotFound(new { message = "Заявка не найдена" });

            return Ok(new { message = "Статус изменен" });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid(); // 403
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}

public class AssignRequest { public int AssigneeUserId { get; set; } }