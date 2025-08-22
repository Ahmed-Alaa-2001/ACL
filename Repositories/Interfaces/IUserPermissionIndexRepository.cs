using ACL.Models;

namespace ACL.Repositories.Interfaces
{
    public interface IUserPermissionIndexRepository : IGenericRepository<UserPermissionIndex>
    {
        Task RebuildIndexForUserAsync(int userId);
        Task RebuildAllIndexesAsync();
        Task<bool> HasPermissionAsync(int userId, string permissionName);
        Task<Dictionary<string, bool>> HasPermissionsAsync(int userId, IEnumerable<string> permissionNames);
        Task<IEnumerable<string>> GetUserPermissionsAsync(int userId);
        Task ClearUserIndexAsync(int userId);
    }
}
