using System.ComponentModel.DataAnnotations;

namespace ACL.Models
{
    public class PermissionGroup
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public virtual ICollection<PermissionGroupPermission> PermissionGroupPermissions { get; set; } = new List<PermissionGroupPermission>();
        public virtual ICollection<UserPermissionGroup> UserPermissionGroups { get; set; } = new List<UserPermissionGroup>();
        public virtual ICollection<UserGroupPermissionGroup> UserGroupPermissionGroups { get; set; } = new List<UserGroupPermissionGroup>();
    }
}