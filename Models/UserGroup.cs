using System.ComponentModel.DataAnnotations;

namespace ACL.Models
{
    public class UserGroup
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

        // Navigation properties
        public virtual ICollection<UserUserGroup> UserUserGroups { get; set; } = new List<UserUserGroup>();
        public virtual ICollection<UserGroupPermission> UserGroupPermissions { get; set; } = new List<UserGroupPermission>();
        public virtual ICollection<UserGroupPermissionGroup> UserGroupPermissionGroups { get; set; } = new List<UserGroupPermissionGroup>();
    }
}
