using System.ComponentModel.DataAnnotations;

namespace ACL.DTOs
{
    public class UserGroupDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public List<UserDto> Users { get; set; } = new List<UserDto>();
        public List<PermissionDto> Permissions { get; set; } = new List<PermissionDto>();
        public List<PermissionGroupDto> PermissionGroups { get; set; } = new List<PermissionGroupDto>();
    }

    public class CreateUserGroupDto
    {
        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Name { get; set; }

        [StringLength(255)]
        public string Description { get; set; }
    }

    public class UpdateUserGroupDto
    {
        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Name { get; set; }

        [StringLength(255)]
        public string Description { get; set; }
    }

    public class AssignUsersToGroupDto
    {
        [Required]
        [MinLength(1, ErrorMessage = "At least one user ID is required.")]
        public List<int> UserIds { get; set; } = new List<int>();
    }

    public class AssignPermissionsToUserGroupDto
    {
        [Required]
        [MinLength(1, ErrorMessage = "At least one permission ID is required.")]
        public List<int> PermissionIds { get; set; } = new List<int>();
    }

    public class AssignPermissionGroupsToUserGroupDto
    {
        [Required]
        [MinLength(1, ErrorMessage = "At least one permission group ID is required.")]
        public List<int> PermissionGroupIds { get; set; } = new List<int>();
    }
}
