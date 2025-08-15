// Lớp này không có các thuộc tính chi tiết trong tài liệu,
// nhưng nó là một phần của thiết kế RBAC.
using System.ComponentModel.DataAnnotations;

namespace ITAM.Core.Models
{
    public class Permission
    {
        [Key]
        public int PermissionId { get; set; }

        [Required]
        [MaxLength(100)]
        public string PermissionName { get; set; }
    }
}