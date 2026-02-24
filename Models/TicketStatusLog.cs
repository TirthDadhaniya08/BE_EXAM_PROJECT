using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BE_EXAM_PROJECT.Models
{
    public class TicketStatusLog
    {
        public int Id { get; set; }

        [ForeignKey("Ticket")]
        public int TicketId { get; set; }
        public Ticket Ticket { get; set; }

        [Required]
        public string OldStatus { get; set; }

        [Required]
        public string NewStatus { get; set; }

        [ForeignKey("ChangedByUser")]
        public int ChangedBy { get; set; }
        public User ChangedByUser { get; set; }

        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
    }
}
