using BE_EXAM_PROJECT.DTOs;
using BE_EXAM_PROJECT.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BE_EXAM_PROJECT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CommentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CommentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("{ticketId}/comments")]
        [Authorize(Roles = "USER,MANAGER,SUPPORT")]
        public async Task<IActionResult> AddComment(int ticketId, [FromBody] CommentsDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Comment))
                return BadRequest("Comment cannot be empty");

            var ticket = await _context.Tickets
                .FirstOrDefaultAsync(t => t.Id == ticketId);

            if (ticket == null)
                return NotFound("Ticket not found");

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return Unauthorized();

            var comment = new TicketComment
            {
                Comment = dto.Comment,
                TicketId = ticket.Id,
                UserId = user.Id,
                CreatedAt = DateTime.UtcNow
            };

            _context.TicketComments.Add(comment);
            await _context.SaveChangesAsync();

            return StatusCode(201, new
            {
                id = comment.Id,
                comment = comment.Comment,
                user = new
                {
                    id = user.Id,
                    name = user.Name,
                    email = user.Email,
                    role = new
                    {
                        id = user.Role.Id,
                        name = user.Role.Name
                    },
                    created_at = user.CreatedAt
                },
                created_at = comment.CreatedAt
            });
        }




        [HttpGet("{ticketId}/comments")]
        [Authorize(Roles = "USER,MANAGER,SUPPORT")]
        public async Task<IActionResult> GetComments(int ticketId)
        {
            // Check if ticket exists
            var ticket = await _context.Tickets
                .FirstOrDefaultAsync(t => t.Id == ticketId);

            if (ticket == null)
                return NotFound("Ticket not found");

            // Get comments with user info
            var comments = await _context.TicketComments
                .Where(c => c.TicketId == ticketId)
                .Include(c => c.User)
                    .ThenInclude(u => u.Role)
                .Select(c => new
                {
                    id = c.Id,
                    comment = c.Comment,
                    user = new
                    {
                        id = c.User.Id,
                        name = c.User.Name,
                        email = c.User.Email,
                        role = new
                        {
                            id = c.User.Role.Id,
                            name = c.User.Role.Name
                        },
                        created_at = c.User.CreatedAt
                    },
                    created_at = c.CreatedAt
                })
                .ToListAsync();

            return Ok(comments);
        }


        [HttpPatch("{id}")]
        [Authorize(Roles = "USER,MANAGER")]
        public async Task<IActionResult> EditComment(int id, [FromBody] CommentsDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Comment))
                return BadRequest("Comment cannot be empty");

            var comment = await _context.TicketComments
                .Include(c => c.User)
                    .ThenInclude(u => u.Role)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (comment == null)
                return NotFound("Comment not found");

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var role = User.FindFirstValue(ClaimTypes.Role);

            // Only author or MANAGER can edit
            if (comment.UserId != userId && role != "MANAGER")
                return Forbid("You are not allowed to edit this comment");

            comment.Comment = dto.Comment;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                id = comment.Id,
                comment = comment.Comment,
                user = new
                {
                    id = comment.User.Id,
                    name = comment.User.Name,
                    email = comment.User.Email,
                    role = new
                    {
                        id = comment.User.Role.Id,
                        name = comment.User.Role.Name
                    },
                    created_at = comment.User.CreatedAt
                },
                created_at = comment.CreatedAt
            });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "USER,MANAGER")]
        public async Task<IActionResult> DeleteComment(int id)
        {
            var comment = await _context.TicketComments
                .FirstOrDefaultAsync(c => c.Id == id);

            if (comment == null)
                return NotFound("Comment not found");

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var role = User.FindFirstValue(ClaimTypes.Role);

            if (comment.UserId != userId && role != "MANAGER")
                return Forbid("You are not allowed to delete this comment");

            _context.TicketComments.Remove(comment);
            await _context.SaveChangesAsync();

            return NoContent(); 
        }

    }
}