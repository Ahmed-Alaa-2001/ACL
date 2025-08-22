using System.ComponentModel.DataAnnotations;

namespace ACL.DTOs
{
    public class PermissionDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class CreatePermissionDto
    {
        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Name { get; set; }

        [StringLength(255)]
        public string Description { get; set; }
    }

    public class UpdatePermissionDto
    {
        [StringLength(255)]
        public string Description { get; set; }
    }
}
