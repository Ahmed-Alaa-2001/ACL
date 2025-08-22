using ACL.Models;

namespace ACL.Repositories.Interfaces
{
    public interface IUserGroupRepository : IGenericRepository<UserGroup>
    {
        Task<UserGroup> GetWithDetailsAsync(int id);
        Task<IEnumerable<User>> GetUsersAsync(int userGroupId);
        Task<IEnumerable<Permission>> GetPermissionsAsync(int userGroupId);
        Task<IEnumerable<PermissionGroup>> GetPermissionGroupsAsync(int userGroupId);
        Task AssignUsersAsync(int userGroupId, IEnumerable<int> userIds);
        Task RemoveUsersAsync(int userGroupId, IEnumerable<int> userIds);
        Task AssignPermissionsAsync(int userGroupId, IEnumerable<int> permissionIds);
        Task RemovePermissionsAsync(int userGroupId, IEnumerable<int> permissionIds);
        Task AssignPermissionGroupsAsync(int userGroupId, IEnumerable<int> permissionGroupIds);
        Task RemovePermissionGroupsAsync(int userGroupId, IEnumerable<int> permissionGroupIds);
    }
}
