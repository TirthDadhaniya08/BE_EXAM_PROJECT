using BE_EXAM_PROJECT.DTOs;
using BE_EXAM_PROJECT.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Security.Claims;

namespace BE_EXAM_PROJECT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TicketsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TicketsController(ApplicationDbContext context)
        {
            _context = context;
        }

 
        [HttpPost]
        [Authorize(Roles = "USER,MANAGER")]
        public async Task<IActionResult> CreateTicket(TicketDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return Unauthorized();

            var ticket = new Ticket
            {
                Title = dto.Title,
                Description = dto.Description,
                Priority = dto.Priority,
                Status = "OPEN",
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            return StatusCode(201, new
            {
                id = ticket.Id,
                title = ticket.Title,
                description = ticket.Description,
                status = ticket.Status,
                priority = ticket.Priority,
                created_at = ticket.CreatedAt
            });
        }


        [HttpGet]
        [Authorize(Roles = "USER,MANAGER,SUPPORT")]
        public async Task<IActionResult> GetTickets()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var role = User.FindFirstValue(ClaimTypes.Role);

            IQueryable<Ticket> query = _context.Tickets
                .Include(t => t.CreatedByUser)
                    .ThenInclude(u => u.Role)
                .Include(t => t.AssignedToUser)
                    .ThenInclude(u => u.Role);

            if (role == "USER")
                query = query.Where(t => t.CreatedBy == userId);

            else if (role == "SUPPORT")
                query = query.Where(t => t.AssignedTo == userId);

            var tickets = await query
                .Select(t => new
                {
                    id = t.Id,
                    title = t.Title,
                    description = t.Description,
                    status = t.Status,
                    priority = t.Priority,

                    created_by = new
                    {
                        id = t.CreatedByUser.Id,
                        name = t.CreatedByUser.Name,
                        email = t.CreatedByUser.Email,
                        role = new
                        {
                            id = t.CreatedByUser.Role.Id,
                            name = t.CreatedByUser.Role.Name
                        },
                        created_at = t.CreatedByUser.CreatedAt
                    },

                    assigned_to = t.AssignedToUser == null ? null : new
                    {
                        id = t.AssignedToUser.Id,
                        name = t.AssignedToUser.Name,
                        email = t.AssignedToUser.Email,
                        role = new
                        {
                            id = t.AssignedToUser.Role.Id,
                            name = t.AssignedToUser.Role.Name
                        },
                        created_at = t.AssignedToUser.CreatedAt
                    },

                    created_at = t.CreatedAt
                })
                .ToListAsync();

            return Ok(tickets);
        }


        [HttpPatch("{id}/assign")]
        [Authorize(Roles = "MANAGER,SUPPORT")]
        public async Task<IActionResult> AssignTicket(int id, TicketDto dto)
        {
            if (dto == null || dto.UserId <= 0)
                return BadRequest("Invalid userId");

            var ticket = await _context.Tickets
                .Include(t => t.CreatedByUser)
                    .ThenInclude(u => u.Role)
                .Include(t => t.AssignedToUser)
                    .ThenInclude(u => u.Role)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null)
                return NotFound("Ticket not found");

            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == dto.UserId);

            if (user == null)
                return NotFound("User not found");

            if (user.Role.Name != "MANAGER" && user.Role.Name != "SUPPORT")
                return Forbid("User role not allowed");

            ticket.AssignedTo = dto.UserId;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                id = ticket.Id,
                title = ticket.Title,
                description = ticket.Description,
                status = ticket.Status,
                priority = ticket.Priority,
                created_by = new
                {
                    id = ticket.CreatedByUser.Id,
                    name = ticket.CreatedByUser.Name,
                    email = ticket.CreatedByUser.Email,
                    role = new
                    {
                        id = ticket.CreatedByUser.Role.Id,
                        name = ticket.CreatedByUser.Role.Name
                    },
                    created_at = ticket.CreatedByUser.CreatedAt
                },
                assigned_to = new
                {
                    id = ticket.AssignedToUser.Id,
                    name = ticket.AssignedToUser.Name,
                    email = ticket.AssignedToUser.Email,
                    role = new
                    {
                        id = ticket.AssignedToUser.Role.Id,
                        name = ticket.AssignedToUser.Role.Name
                    },
                    created_at = ticket.AssignedToUser.CreatedAt
                },
                created_at = ticket.CreatedAt
            });
        }


        [HttpDelete("{id}")]
        [Authorize(Roles = "MANAGER")]
        public async Task<IActionResult> DeleteTicket(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);

            if (ticket == null)
                return NotFound("Ticket not found");

            _context.Tickets.Remove(ticket);
            await _context.SaveChangesAsync();

            return NoContent(); // 204 No Content
        }

    }
}