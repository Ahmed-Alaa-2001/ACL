using System.ComponentModel.DataAnnotations;

namespace ACL.DTOs
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public List<PermissionDto> DirectPermissions { get; set; } = new List<PermissionDto>();
        public List<PermissionGroupDto> PermissionGroups { get; set; } = new List<PermissionGroupDto>();
        public List<UserGroupDto> UserGroups { get; set; } = new List<UserGroupDto>();
        public List<string> EffectivePermissions { get; set; } = new List<string>();
    }

    public class CreateUserDto
    {
        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string Username { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(255)]
        public string Email { get; set; }

        [StringLength(50)]
        public string FirstName { get; set; }

        [StringLength(50)]
        public string LastName { get; set; }

        public bool IsActive { get; set; } = true;
    }

    public class UpdateUserDto
    {
        [EmailAddress]
        [StringLength(255)]
        public string Email { get; set; }

        [StringLength(50)]
        public string FirstName { get; set; }

        [StringLength(50)]
        public string LastName { get; set; }

        public bool IsActive { get; set; }
    }

    public class AssignPermissionsToUserDto
    {
        [MinLength(1, ErrorMessage = "At least one permission ID is required.")]
        public List<int> PermissionIds { get; set; } = new List<int>();
    }

    public class AssignPermissionGroupsToUserDto
    {
        [MinLength(1, ErrorMessage = "At least one permission group ID is required.")]
        public List<int> PermissionGroupIds { get; set; } = new List<int>();
    }

    public class AssignUserGroupsToUserDto
    {
        [MinLength(1, ErrorMessage = "At least one user group ID is required.")]
        public List<int> UserGroupIds { get; set; } = new List<int>();
    }

    public class PermissionCheckDto
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string PermissionName { get; set; }
    }

    public class BulkPermissionCheckDto
    {
        [Required]
        public int UserId { get; set; }

        [MinLength(1, ErrorMessage = "At least one permission name is required.")]
        public List<string> PermissionNames { get; set; } = new List<string>();
    }

    public class PermissionCheckResultDto
    {
        public bool HasPermission { get; set; }
        public string PermissionName { get; set; }
    }

    public class BulkPermissionCheckResultDto
    {
        public int UserId { get; set; }
        public List<PermissionCheckResultDto> Results { get; set; } = new List<PermissionCheckResultDto>();
    }
}
