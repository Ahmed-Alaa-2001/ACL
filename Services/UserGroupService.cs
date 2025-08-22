using AutoMapper;
using ACL.DTOs;
using ACL.Models;
using ACL.Repositories.Interfaces;
using ACL.Services.Interfaces;

namespace ACL.Services
{
    public class UserGroupService : IUserGroupService
    {
        private readonly IUserGroupRepository _userGroupRepository;
        private readonly IMapper _mapper;

        public UserGroupService(IUserGroupRepository userGroupRepository, IMapper mapper)
        {
            _userGroupRepository = userGroupRepository;
            _mapper = mapper;
        }

        public async Task<ApiResponse<IEnumerable<UserGroupDto>>> GetAllUserGroupsAsync()
        {
            try
            {
                var userGroups = await _userGroupRepository.GetAllAsync();
                var userGroupDtos = _mapper.Map<IEnumerable<UserGroupDto>>(userGroups);
                
                return new ApiResponse<IEnumerable<UserGroupDto>>
                {
                    Success = true,
                    Data = userGroupDtos,
                    Message = "User groups retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<UserGroupDto>>
                {
                    Success = false,
                    Message = "Error retrieving user groups",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<PaginatedResponse<UserGroupDto>>> GetPagedUserGroupsAsync(PaginationQuery query)
        {
            try
            {
                var pagedUserGroups = await _userGroupRepository.GetPagedAsync(query);
                var userGroupDtos = _mapper.Map<List<UserGroupDto>>(pagedUserGroups.Data);
                
                var response = new PaginatedResponse<UserGroupDto>
                {
                    Data = userGroupDtos,
                    TotalCount = pagedUserGroups.TotalCount,
                    Page = pagedUserGroups.Page,
                    PageSize = pagedUserGroups.PageSize
                };

                return new ApiResponse<PaginatedResponse<UserGroupDto>>
                {
                    Success = true,
                    Data = response,
                    Message = "User groups retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<PaginatedResponse<UserGroupDto>>
                {
                    Success = false,
                    Message = "Error retrieving user groups",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<UserGroupDto>> GetUserGroupByIdAsync(int id)
        {
            try
            {
                var userGroup = await _userGroupRepository.GetWithDetailsAsync(id);
                if (userGroup == null)
                {
                    return new ApiResponse<UserGroupDto>
                    {
                        Success = false,
                        Message = "User group not found"
                    };
                }

                var userGroupDto = _mapper.Map<UserGroupDto>(userGroup);
                return new ApiResponse<UserGroupDto>
                {
                    Success = true,
                    Data = userGroupDto,
                    Message = "User group retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<UserGroupDto>
                {
                    Success = false,
                    Message = "Error retrieving user group",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<UserGroupDto>> CreateUserGroupAsync(CreateUserGroupDto createDto)
        {
            try
            {
                var userGroup = _mapper.Map<UserGroup>(createDto);
                userGroup.CreatedAt = DateTime.UtcNow;
                userGroup.UpdatedAt = DateTime.UtcNow;

                var createdUserGroup = await _userGroupRepository.AddAsync(userGroup);
                var result = await _userGroupRepository.GetWithDetailsAsync(createdUserGroup.Id);
                var userGroupDto = _mapper.Map<UserGroupDto>(result);

                return new ApiResponse<UserGroupDto>
                {
                    Success = true,
                    Data = userGroupDto,
                    Message = "User group created successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<UserGroupDto>
                {
                    Success = false,
                    Message = "Error creating user group",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<UserGroupDto>> UpdateUserGroupAsync(int id, UpdateUserGroupDto updateDto)
        {
            try
            {
                var userGroup = await _userGroupRepository.GetByIdAsync(id);
                if (userGroup == null)
                {
                    return new ApiResponse<UserGroupDto>
                    {
                        Success = false,
                        Message = "User group not found"
                    };
                }

                _mapper.Map(updateDto, userGroup);
                userGroup.UpdatedAt = DateTime.UtcNow;

                await _userGroupRepository.UpdateAsync(userGroup);
                var result = await _userGroupRepository.GetWithDetailsAsync(id);
                var userGroupDto = _mapper.Map<UserGroupDto>(result);

                return new ApiResponse<UserGroupDto>
                {
                    Success = true,
                    Data = userGroupDto,
                    Message = "User group updated successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<UserGroupDto>
                {
                    Success = false,
                    Message = "Error updating user group",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<bool>> DeleteUserGroupAsync(int id)
        {
            try
            {
                var userGroup = await _userGroupRepository.GetByIdAsync(id);
                if (userGroup == null)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "User group not found"
                    };
                }

                await _userGroupRepository.DeleteAsync(id);

                return new ApiResponse<bool>
                {
                    Success = true,
                    Data = true,
                    Message = "User group deleted successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Error deleting user group",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<bool>> AssignUsersToGroupAsync(int userGroupId, AssignUsersToGroupDto assignDto)
        {
            try
            {
                await _userGroupRepository.AssignUsersAsync(userGroupId, assignDto.UserIds);
                return new ApiResponse<bool>
                {
                    Success = true,
                    Data = true,
                    Message = "Users assigned successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Error assigning users",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<bool>> RemoveUsersFromGroupAsync(int userGroupId, List<int> userIds)
        {
            try
            {
                await _userGroupRepository.RemoveUsersAsync(userGroupId, userIds);
                return new ApiResponse<bool>
                {
                    Success = true,
                    Data = true,
                    Message = "Users removed successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Error removing users",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<bool>> AssignPermissionsToUserGroupAsync(int userGroupId, AssignPermissionsToUserGroupDto assignDto)
        {
            try
            {
                await _userGroupRepository.AssignPermissionsAsync(userGroupId, assignDto.PermissionIds);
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

        public async Task<ApiResponse<bool>> RemovePermissionsFromUserGroupAsync(int userGroupId, List<int> permissionIds)
        {
            try
            {
                await _userGroupRepository.RemovePermissionsAsync(userGroupId, permissionIds);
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

        public async Task<ApiResponse<bool>> AssignPermissionGroupsToUserGroupAsync(int userGroupId, AssignPermissionGroupsToUserGroupDto assignDto)
        {
            try
            {
                await _userGroupRepository.AssignPermissionGroupsAsync(userGroupId, assignDto.PermissionGroupIds);
                return new ApiResponse<bool>
                {
                    Success = true,
                    Data = true,
                    Message = "Permission groups assigned successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Error assigning permission groups",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<bool>> RemovePermissionGroupsFromUserGroupAsync(int userGroupId, List<int> permissionGroupIds)
        {
            try
            {
                await _userGroupRepository.RemovePermissionGroupsAsync(userGroupId, permissionGroupIds);
                return new ApiResponse<bool>
                {
                    Success = true,
                    Data = true,
                    Message = "Permission groups removed successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Error removing permission groups",
                    Errors = new List<string> { ex.Message }
                };
            }
        }
    }
}
