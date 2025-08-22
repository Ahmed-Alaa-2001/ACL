using AutoMapper;
using ACL.DTOs;
using ACL.Models;
using ACL.Repositories.Interfaces;
using ACL.Services.Interfaces;

namespace ACL.Services
{
    public class PermissionService : IPermissionService
    {
        private readonly IPermissionRepository _permissionRepository;
        private readonly IMapper _mapper;

        public PermissionService(IPermissionRepository permissionRepository, IMapper mapper)
        {
            _permissionRepository = permissionRepository;
            _mapper = mapper;
        }

        public async Task<ApiResponse<IEnumerable<PermissionDto>>> GetAllPermissionsAsync()
        {
            try
            {
                var permissions = await _permissionRepository.GetAllAsync();
                var permissionDtos = _mapper.Map<IEnumerable<PermissionDto>>(permissions);
                
                return new ApiResponse<IEnumerable<PermissionDto>>
                {
                    Success = true,
                    Data = permissionDtos,
                    Message = "Permissions retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<PermissionDto>>
                {
                    Success = false,
                    Message = "Error retrieving permissions",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<PaginatedResponse<PermissionDto>>> GetPagedPermissionsAsync(PaginationQuery query)
        {
            try
            {
                var pagedPermissions = await _permissionRepository.GetPagedAsync(query);
                var permissionDtos = _mapper.Map<List<PermissionDto>>(pagedPermissions.Data);
                
                var response = new PaginatedResponse<PermissionDto>
                {
                    Data = permissionDtos,
                    TotalCount = pagedPermissions.TotalCount,
                    Page = pagedPermissions.Page,
                    PageSize = pagedPermissions.PageSize
                };

                return new ApiResponse<PaginatedResponse<PermissionDto>>
                {
                    Success = true,
                    Data = response,
                    Message = "Permissions retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<PaginatedResponse<PermissionDto>>
                {
                    Success = false,
                    Message = "Error retrieving permissions",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<PermissionDto>> GetPermissionByIdAsync(int id)
        {
            try
            {
                var permission = await _permissionRepository.GetByIdAsync(id);
                if (permission == null)
                {
                    return new ApiResponse<PermissionDto>
                    {
                        Success = false,
                        Message = "Permission not found"
                    };
                }

                var permissionDto = _mapper.Map<PermissionDto>(permission);
                return new ApiResponse<PermissionDto>
                {
                    Success = true,
                    Data = permissionDto,
                    Message = "Permission retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<PermissionDto>
                {
                    Success = false,
                    Message = "Error retrieving permission",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<PermissionDto>> GetPermissionByNameAsync(string name)
        {
            try
            {
                var permission = await _permissionRepository.GetByNameAsync(name);
                if (permission == null)
                {
                    return new ApiResponse<PermissionDto>
                    {
                        Success = false,
                        Message = "Permission not found"
                    };
                }

                var permissionDto = _mapper.Map<PermissionDto>(permission);
                return new ApiResponse<PermissionDto>
                {
                    Success = true,
                    Data = permissionDto,
                    Message = "Permission retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<PermissionDto>
                {
                    Success = false,
                    Message = "Error retrieving permission",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<PermissionDto>> CreatePermissionAsync(CreatePermissionDto createDto)
        {
            try
            {
                if (await _permissionRepository.ExistsByNameAsync(createDto.Name))
                {
                    return new ApiResponse<PermissionDto>
                    {
                        Success = false,
                        Message = "Permission with this name already exists"
                    };
                }

                var permission = _mapper.Map<Permission>(createDto);
                permission.CreatedAt = DateTime.UtcNow;
                permission.UpdatedAt = DateTime.UtcNow;

                var createdPermission = await _permissionRepository.AddAsync(permission);
                var permissionDto = _mapper.Map<PermissionDto>(createdPermission);

                return new ApiResponse<PermissionDto>
                {
                    Success = true,
                    Data = permissionDto,
                    Message = "Permission created successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<PermissionDto>
                {
                    Success = false,
                    Message = "Error creating permission",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<PermissionDto>> UpdatePermissionAsync(int id, UpdatePermissionDto updateDto)
        {
            try
            {
                var permission = await _permissionRepository.GetByIdAsync(id);
                if (permission == null)
                {
                    return new ApiResponse<PermissionDto>
                    {
                        Success = false,
                        Message = "Permission not found"
                    };
                }

                _mapper.Map(updateDto, permission);
                permission.UpdatedAt = DateTime.UtcNow;

                var updatedPermission = await _permissionRepository.UpdateAsync(permission);
                var permissionDto = _mapper.Map<PermissionDto>(updatedPermission);

                return new ApiResponse<PermissionDto>
                {
                    Success = true,
                    Data = permissionDto,
                    Message = "Permission updated successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<PermissionDto>
                {
                    Success = false,
                    Message = "Error updating permission",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<bool>> DeletePermissionAsync(int id)
        {
            try
            {
                var permission = await _permissionRepository.GetByIdAsync(id);
                if (permission == null)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Permission not found"
                    };
                }

                await _permissionRepository.DeleteAsync(id);

                return new ApiResponse<bool>
                {
                    Success = true,
                    Data = true,
                    Message = "Permission deleted successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Error deleting permission",
                    Errors = new List<string> { ex.Message }
                };
            }
        }
    }
}