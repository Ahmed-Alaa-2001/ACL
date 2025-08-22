using System.ComponentModel.DataAnnotations;

namespace ACL.DTOs
{
    public class PermissionGroupDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public List<PermissionDto> Permissions { get; set; } = new List<PermissionDto>();
    }

    public class CreatePermissionGroupDto
    {
        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Name { get; set; }
        
        [StringLength(255)]
        public string Description { get; set; }
        
        [MinLength(1, ErrorMessage = "At least one permission ID is required.")]
        public List<int> PermissionIds { get; set; } = new List<int>();
    }

    public class UpdatePermissionGroupDto
    {
        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Name { get; set; }

        [StringLength(255)]
        public string Description { get; set; }
    }

    public class AssignPermissionsToGroupDto
    {
        [MinLength(1, ErrorMessage = "At least one permission ID is required.")]
        public List<int> PermissionIds { get; set; } = new List<int>();
    }
}
