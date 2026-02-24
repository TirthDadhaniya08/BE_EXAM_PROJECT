using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BE_EXAM_PROJECT.Models
{
    public class Role
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Role name is required.")]
        [RegularExpression("MANAGER|SUPPORT|USER", ErrorMessage = "Role must be MANAGER, SUPPORT, or USER.")]
        public string Name { get; set; } 

        public ICollection<User> Users { get; set; } = new List<User>();
    }
}