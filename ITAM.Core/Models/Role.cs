using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ITAM.Core.Models
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }

        [Required]
        [MaxLength(50)]
        public string RoleName { get; set; }

        // Mối quan hệ 1-n với User
        public virtual ICollection<User> Users { get; set; }
    }
}