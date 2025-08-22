using ACL.DTOs;

namespace ACL.Services.Interfaces
{
    public interface IPermissionService
    {
        Task<ApiResponse<IEnumerable<PermissionDto>>> GetAllPermissionsAsync();
        Task<ApiResponse<PaginatedResponse<PermissionDto>>> GetPagedPermissionsAsync(PaginationQuery query);
        Task<ApiResponse<PermissionDto>> GetPermissionByIdAsync(int id);
        Task<ApiResponse<PermissionDto>> GetPermissionByNameAsync(string name);
        Task<ApiResponse<PermissionDto>> CreatePermissionAsync(CreatePermissionDto createDto);
        Task<ApiResponse<PermissionDto>> UpdatePermissionAsync(int id, UpdatePermissionDto updateDto);
        Task<ApiResponse<bool>> DeletePermissionAsync(int id);
    }
}
