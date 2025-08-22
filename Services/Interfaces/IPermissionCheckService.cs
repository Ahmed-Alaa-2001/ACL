using ACL.DTOs;

namespace ACL.Services.Interfaces
{
    public interface IPermissionCheckService
    {
        Task<bool> UserHasPermissionAsync(int userId, string permission);
        Task<Dictionary<string, bool>> UserHasPermissionsAsync(int userId, params string[] permissions);
        Task<ApiResponse<T>> CheckPermissionAsync<T>(int userId, string permission, Func<Task<ApiResponse<T>>> action);
        Task<ApiResponse<T>> CheckPermissionAsync<T>(int userId, string permission, T data);
    }
}
