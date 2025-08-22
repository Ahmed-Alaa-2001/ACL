using ACL.Models;

namespace ACL.Repositories.Interfaces
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User> GetByUsernameAsync(string username);
        Task<User> GetByEmailAsync(string email);
        Task<User> GetWithDetailsAsync(int id);
        Task<IEnumerable<Permission>> GetDirectPermissionsAsync(int userId);
        Task<IEnumerable<PermissionGroup>> GetPermissionGroupsAsync(int userId);
        Task<IEnumerable<UserGroup>> GetUserGroupsAsync(int userId);
        Task<IEnumerable<string>> GetEffectivePermissionsAsync(int userId);
        Task AssignDirectPermissionsAsync(int userId, IEnumerable<int> permissionIds);
        Task RemoveDirectPermissionsAsync(int userId, IEnumerable<int> permissionIds);
        Task AssignPermissionGroupsAsync(int userId, IEnumerable<int> permissionGroupIds);
        Task RemovePermissionGroupsAsync(int userId, IEnumerable<int> permissionGroupIds);
        Task AssignUserGroupsAsync(int userId, IEnumerable<int> userGroupIds);
        Task RemoveUserGroupsAsync(int userId, IEnumerable<int> userGroupIds);
        Task<bool> HasPermissionAsync(int userId, string permissionName);
        Task<Dictionary<string, bool>> HasPermissionsAsync(int userId, IEnumerable<string> permissionNames);
    }
}
