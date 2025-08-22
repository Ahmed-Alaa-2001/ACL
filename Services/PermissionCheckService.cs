using ACL.DTOs;
using ACL.Services.Interfaces;
using ACL.Repositories.Interfaces;

namespace ACL.Services
{
    public class PermissionCheckService : IPermissionCheckService
    {
        private readonly IUserPermissionIndexRepository _userPermissionIndexRepository;

        public PermissionCheckService(IUserPermissionIndexRepository userPermissionIndexRepository)
        {
            _userPermissionIndexRepository = userPermissionIndexRepository;
        }

        public async Task<bool> UserHasPermissionAsync(int userId, string permission)
        {
            return await _userPermissionIndexRepository.HasPermissionAsync(userId, permission);
        }

        public async Task<Dictionary<string, bool>> UserHasPermissionsAsync(int userId, params string[] permissions)
        {
            return await _userPermissionIndexRepository.HasPermissionsAsync(userId, permissions);
        }

        public async Task<ApiResponse<T>> CheckPermissionAsync<T>(int userId, string permission, Func<Task<ApiResponse<T>>> action)
        {
            var hasPermission = await UserHasPermissionAsync(userId, permission);
            if (!hasPermission)
            {
                return new ApiResponse<T>
                {
                    Success = false,
                    Message = $"Access denied. Required permission: {permission}",
                    Errors = new List<string> { "Insufficient permissions" }
                };
            }

            return await action();
        }

        public async Task<ApiResponse<T>> CheckPermissionAsync<T>(int userId, string permission, T data)
        {
            var hasPermission = await UserHasPermissionAsync(userId, permission);
            if (!hasPermission)
            {
                return new ApiResponse<T>
                {
                    Success = false,
                    Message = $"Access denied. Required permission: {permission}",
                    Errors = new List<string> { "Insufficient permissions" }
                };
            }

            return new ApiResponse<T>
            {
                Success = true,
                Data = data,
                Message = "Operation completed successfully"
            };
        }
    }
}
