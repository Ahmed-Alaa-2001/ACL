using System.ComponentModel.DataAnnotations;

namespace ACL.Models
{
    public class PermissionGroupPermission
    {
        public int PermissionGroupId { get; set; }
        public int PermissionId { get; set; }
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

        public virtual PermissionGroup PermissionGroup { get; set; }
        public virtual Permission Permission { get; set; }
    }

    public class UserPermission
    {
        public int UserId { get; set; }
        public int PermissionId { get; set; }
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

        public virtual User User { get; set; }
        public virtual Permission Permission { get; set; }
    }

    public class UserPermissionGroup
    {
        public int UserId { get; set; }
        public int PermissionGroupId { get; set; }
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

        public virtual User User { get; set; }
        public virtual PermissionGroup PermissionGroup { get; set; }
    }

    public class UserUserGroup
    {
        public int UserId { get; set; }
        public int UserGroupId { get; set; }
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

        public virtual User User { get; set; }
        public virtual UserGroup UserGroup { get; set; }
    }

    public class UserGroupPermission
    {
        public int UserGroupId { get; set; }
        public int PermissionId { get; set; }
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

        public virtual UserGroup UserGroup { get; set; }
        public virtual Permission Permission { get; set; }
    }

    public class UserGroupPermissionGroup
    {
        public int UserGroupId { get; set; }
        public int PermissionGroupId { get; set; }
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

        public virtual UserGroup UserGroup { get; set; }
        public virtual PermissionGroup PermissionGroup { get; set; }
    }

    public class UserPermissionIndex
    {
        [Key]
        public int Id { get; set; }
        
        public int UserId { get; set; }
        public int PermissionId { get; set; }
        
        [Required]
        [StringLength(200)]
        public string PermissionName { get; set; }
        
        public DateTime ComputedAt { get; set; } = DateTime.UtcNow;

        public virtual User User { get; set; }
    }
}