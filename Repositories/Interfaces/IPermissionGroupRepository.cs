using ACL.Models;

namespace ACL.Repositories.Interfaces
{
    public interface IPermissionGroupRepository : IGenericRepository<PermissionGroup>
    {
        Task<PermissionGroup> GetWithPermissionsAsync(int id);
        Task<IEnumerable<Permission>> GetPermissionsAsync(int permissionGroupId);
        Task AssignPermissionsAsync(int permissionGroupId, IEnumerable<int> permissionIds);
        Task RemovePermissionsAsync(int permissionGroupId, IEnumerable<int> permissionIds);
        Task ClearPermissionsAsync(int permissionGroupId);
    }
}
