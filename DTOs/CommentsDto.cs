using System.ComponentModel.DataAnnotations;

namespace BE_EXAM_PROJECT.DTOs
{
    public class CommentsDto
    {
        [Required] 
        public string Comment { get; set; }
    }
}
