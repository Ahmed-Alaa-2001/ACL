using ACL.DTOs;

namespace ACL.Services.Interfaces
{
    public interface IPermissionGroupService
    {
        Task<ApiResponse<IEnumerable<PermissionGroupDto>>> GetAllPermissionGroupsAsync();
        Task<ApiResponse<PaginatedResponse<PermissionGroupDto>>> GetPagedPermissionGroupsAsync(PaginationQuery query);
        Task<ApiResponse<PermissionGroupDto>> GetPermissionGroupByIdAsync(int id);
        Task<ApiResponse<PermissionGroupDto>> CreatePermissionGroupAsync(CreatePermissionGroupDto createDto);
        Task<ApiResponse<PermissionGroupDto>> UpdatePermissionGroupAsync(int id, UpdatePermissionGroupDto updateDto);
        Task<ApiResponse<bool>> DeletePermissionGroupAsync(int id);
        Task<ApiResponse<bool>> AssignPermissionsToGroupAsync(int permissionGroupId, AssignPermissionsToGroupDto assignDto);
        Task<ApiResponse<bool>> RemovePermissionsFromGroupAsync(int permissionGroupId, List<int> permissionIds);
    }
}
