using ACL.DTOs;

namespace ACL.Services.Interfaces
{
    public interface IUserGroupService
    {
        Task<ApiResponse<IEnumerable<UserGroupDto>>> GetAllUserGroupsAsync();
        Task<ApiResponse<PaginatedResponse<UserGroupDto>>> GetPagedUserGroupsAsync(PaginationQuery query);
        Task<ApiResponse<UserGroupDto>> GetUserGroupByIdAsync(int id);
        Task<ApiResponse<UserGroupDto>> CreateUserGroupAsync(CreateUserGroupDto createDto);
        Task<ApiResponse<UserGroupDto>> UpdateUserGroupAsync(int id, UpdateUserGroupDto updateDto);
        Task<ApiResponse<bool>> DeleteUserGroupAsync(int id);
        Task<ApiResponse<bool>> AssignUsersToGroupAsync(int userGroupId, AssignUsersToGroupDto assignDto);
        Task<ApiResponse<bool>> RemoveUsersFromGroupAsync(int userGroupId, List<int> userIds);
        Task<ApiResponse<bool>> AssignPermissionsToUserGroupAsync(int userGroupId, AssignPermissionsToUserGroupDto assignDto);
        Task<ApiResponse<bool>> RemovePermissionsFromUserGroupAsync(int userGroupId, List<int> permissionIds);
        Task<ApiResponse<bool>> AssignPermissionGroupsToUserGroupAsync(int userGroupId, AssignPermissionGroupsToUserGroupDto assignDto);
        Task<ApiResponse<bool>> RemovePermissionGroupsFromUserGroupAsync(int userGroupId, List<int> permissionGroupIds);
    }
}
