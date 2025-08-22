using AutoMapper;
using ACL.DTOs;
using ACL.Models;
using ACL.Repositories.Interfaces;
using ACL.Services.Interfaces;

namespace ACL.Services
{
    public class PermissionGroupService : IPermissionGroupService
    {
        private readonly IPermissionGroupRepository _permissionGroupRepository;
        private readonly IMapper _mapper;

        public PermissionGroupService(IPermissionGroupRepository permissionGroupRepository, IMapper mapper)
        {
            _permissionGroupRepository = permissionGroupRepository;
            _mapper = mapper;
        }

        public async Task<ApiResponse<IEnumerable<PermissionGroupDto>>> GetAllPermissionGroupsAsync()
        {
            try
            {
                var permissionGroups = await _permissionGroupRepository.GetAllAsync();
                var permissionGroupDtos = _mapper.Map<IEnumerable<PermissionGroupDto>>(permissionGroups);
                
                return new ApiResponse<IEnumerable<PermissionGroupDto>>
                {
                    Success = true,
                    Data = permissionGroupDtos,
                    Message = "Permission groups retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<PermissionGroupDto>>
                {
                    Success = false,
                    Message = "Error retrieving permission groups",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<PaginatedResponse<PermissionGroupDto>>> GetPagedPermissionGroupsAsync(PaginationQuery query)
        {
            try
            {
                var pagedPermissionGroups = await _permissionGroupRepository.GetPagedAsync(query);
                var permissionGroupDtos = _mapper.Map<List<PermissionGroupDto>>(pagedPermissionGroups.Data);
                
                var response = new PaginatedResponse<PermissionGroupDto>
                {
                    Data = permissionGroupDtos,
                    TotalCount = pagedPermissionGroups.TotalCount,
                    Page = pagedPermissionGroups.Page,
                    PageSize = pagedPermissionGroups.PageSize
                };

                return new ApiResponse<PaginatedResponse<PermissionGroupDto>>
                {
                    Success = true,
                    Data = response,
                    Message = "Permission groups retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<PaginatedResponse<PermissionGroupDto>>
                {
                    Success = false,
                    Message = "Error retrieving permission groups",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<PermissionGroupDto>> GetPermissionGroupByIdAsync(int id)
        {
            try
            {
                var permissionGroup = await _permissionGroupRepository.GetWithPermissionsAsync(id);
                if (permissionGroup == null)
                {
                    return new ApiResponse<PermissionGroupDto>
                    {
                        Success = false,
                        Message = "Permission group not found"
                    };
                }

                var permissionGroupDto = _mapper.Map<PermissionGroupDto>(permissionGroup);
                return new ApiResponse<PermissionGroupDto>
                {
                    Success = true,
                    Data = permissionGroupDto,
                    Message = "Permission group retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<PermissionGroupDto>
                {
                    Success = false,
                    Message = "Error retrieving permission group",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<PermissionGroupDto>> CreatePermissionGroupAsync(CreatePermissionGroupDto createDto)
        {
            try
            {
                var permissionGroup = _mapper.Map<PermissionGroup>(createDto);
                permissionGroup.CreatedAt = DateTime.UtcNow;
                permissionGroup.UpdatedAt = DateTime.UtcNow;

                var createdPermissionGroup = await _permissionGroupRepository.AddAsync(permissionGroup);

                if (createDto.PermissionIds?.Any() == true)
                {
                    await _permissionGroupRepository.AssignPermissionsAsync(createdPermissionGroup.Id, createDto.PermissionIds);
                }

                var result = await _permissionGroupRepository.GetWithPermissionsAsync(createdPermissionGroup.Id);
                var permissionGroupDto = _mapper.Map<PermissionGroupDto>(result);

                return new ApiResponse<PermissionGroupDto>
                {
                    Success = true,
                    Data = permissionGroupDto,
                    Message = "Permission group created successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<PermissionGroupDto>
                {
                    Success = false,
                    Message = "Error creating permission group",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<PermissionGroupDto>> UpdatePermissionGroupAsync(int id, UpdatePermissionGroupDto updateDto)
        {
            try
            {
                var permissionGroup = await _permissionGroupRepository.GetByIdAsync(id);
                if (permissionGroup == null)
                {
                    return new ApiResponse<PermissionGroupDto>
                    {
                        Success = false,
                        Message = "Permission group not found"
                    };
                }

                _mapper.Map(updateDto, permissionGroup);
                permissionGroup.UpdatedAt = DateTime.UtcNow;

                await _permissionGroupRepository.UpdateAsync(permissionGroup);
                var result = await _permissionGroupRepository.GetWithPermissionsAsync(id);
                var permissionGroupDto = _mapper.Map<PermissionGroupDto>(result);

                return new ApiResponse<PermissionGroupDto>
                {
                    Success = true,
                    Data = permissionGroupDto,
                    Message = "Permission group updated successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<PermissionGroupDto>
                {
                    Success = false,
                    Message = "Error updating permission group",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<bool>> DeletePermissionGroupAsync(int id)
        {
            try
            {
                var permissionGroup = await _permissionGroupRepository.GetByIdAsync(id);
                if (permissionGroup == null)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Permission group not found"
                    };
                }

                await _permissionGroupRepository.DeleteAsync(id);

                return new ApiResponse<bool>
                {
                    Success = true,
                    Data = true,
                    Message = "Permission group deleted successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Error deleting permission group",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<bool>> AssignPermissionsToGroupAsync(int permissionGroupId, AssignPermissionsToGroupDto assignDto)
        {
            try
            {
                var permissionGroup = await _permissionGroupRepository.GetByIdAsync(permissionGroupId);
                if (permissionGroup == null)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Permission group not found"
                    };
                }

                await _permissionGroupRepository.AssignPermissionsAsync(permissionGroupId, assignDto.PermissionIds);

                return new ApiResponse<bool>
                {
                    Success = true,
                    Data = true,
                    Message = "Permissions assigned successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Error assigning permissions",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<bool>> RemovePermissionsFromGroupAsync(int permissionGroupId, List<int> permissionIds)
        {
            try
            {
                var permissionGroup = await _permissionGroupRepository.GetByIdAsync(permissionGroupId);
                if (permissionGroup == null)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Permission group not found"
                    };
                }

                await _permissionGroupRepository.RemovePermissionsAsync(permissionGroupId, permissionIds);

                return new ApiResponse<bool>
                {
                    Success = true,
                    Data = true,
                    Message = "Permissions removed successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Error removing permissions",
                    Errors = new List<string> { ex.Message }
                };
            }
        }
    }
}
