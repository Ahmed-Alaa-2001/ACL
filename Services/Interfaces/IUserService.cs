using ACL.DTOs;

namespace ACL.Services.Interfaces
{
    public interface IUserService
    {
        Task<ApiResponse<IEnumerable<UserDto>>> GetAllUsersAsync();
        Task<ApiResponse<PaginatedResponse<UserDto>>> GetPagedUsersAsync(PaginationQuery query);
        Task<ApiResponse<UserDto>> GetUserByIdAsync(int id);
        Task<ApiResponse<UserDto>> GetUserByUsernameAsync(string username);
        Task<ApiResponse<UserDto>> CreateUserAsync(CreateUserDto createDto);
        Task<ApiResponse<UserDto>> UpdateUserAsync(int id, UpdateUserDto updateDto);
        Task<ApiResponse<bool>> DeleteUserAsync(int id);
        Task<ApiResponse<bool>> AssignDirectPermissionsToUserAsync(int userId, AssignPermissionsToUserDto assignDto);
        Task<ApiResponse<bool>> RemoveDirectPermissionsFromUserAsync(int userId, List<int> permissionIds);
        Task<ApiResponse<bool>> AssignPermissionGroupsToUserAsync(int userId, AssignPermissionGroupsToUserDto assignDto);
        Task<ApiResponse<bool>> RemovePermissionGroupsFromUserAsync(int userId, List<int> permissionGroupIds);
        Task<ApiResponse<bool>> AssignUserGroupsToUserAsync(int userId, AssignUserGroupsToUserDto assignDto);
        Task<ApiResponse<bool>> RemoveUserGroupsFromUserAsync(int userId, List<int> userGroupIds);
        Task<ApiResponse<PermissionCheckResultDto>> CheckUserPermissionAsync(PermissionCheckDto checkDto);
        Task<ApiResponse<BulkPermissionCheckResultDto>> CheckUserPermissionsAsync(BulkPermissionCheckDto checkDto);
        Task<ApiResponse<IEnumerable<string>>> GetUserEffectivePermissionsAsync(int userId);
        Task<ApiResponse<bool>> RebuildUserPermissionIndexAsync(int userId);
        Task<ApiResponse<bool>> RebuildAllPermissionIndexesAsync();
    }
}
