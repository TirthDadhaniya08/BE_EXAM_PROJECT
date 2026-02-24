using System.ComponentModel.DataAnnotations;

namespace BE_EXAM_PROJECT.DTOs
{
    public class TicketDto
    {
        public int UserId { get; set; }

        [Required]
        [MinLength(5, ErrorMessage = "Title must be at least 5 characters.")]
        public string Title { get; set; }

        [Required]
        [MinLength(10, ErrorMessage = "Description must be at least 10 characters.")]
        public string Description { get; set; }

        [Required]
        [RegularExpression("LOW|MEDIUM|HIGH", ErrorMessage = "Priority must be LOW, MEDIUM, or HIGH.")]
        public string Priority { get; set; }

        [Required]
        [RegularExpression("OPEN|IN_PROGRESS|RESOLVED|CLOSED", ErrorMessage = "Status must be one of OPEN, IN_PROGRESS, RESOLVED, CLOSED.")]
        public string Status { get; set; }
    }
}
