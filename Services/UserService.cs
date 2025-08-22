using AutoMapper;
using ACL.DTOs;
using ACL.Models;
using ACL.Repositories.Interfaces;
using ACL.Services.Interfaces;

namespace ACL.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserPermissionIndexRepository _userPermissionIndexRepository;
        private readonly IMapper _mapper;

        public UserService(
            IUserRepository userRepository,
            IUserPermissionIndexRepository userPermissionIndexRepository,
            IMapper mapper)
        {
            _userRepository = userRepository;
            _userPermissionIndexRepository = userPermissionIndexRepository;
            _mapper = mapper;
        }

        public async Task<ApiResponse<IEnumerable<UserDto>>> GetAllUsersAsync()
        {
            try
            {
                var users = await _userRepository.GetAllAsync();
                var userDtos = _mapper.Map<IEnumerable<UserDto>>(users);
                
                return new ApiResponse<IEnumerable<UserDto>>
                {
                    Success = true,
                    Data = userDtos,
                    Message = "Users retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<UserDto>>
                {
                    Success = false,
                    Message = "Error retrieving users",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<PaginatedResponse<UserDto>>> GetPagedUsersAsync(PaginationQuery query)
        {
            try
            {
                var pagedUsers = await _userRepository.GetPagedAsync(query);
                var userDtos = _mapper.Map<List<UserDto>>(pagedUsers.Data);
                
                var response = new PaginatedResponse<UserDto>
                {
                    Data = userDtos,
                    TotalCount = pagedUsers.TotalCount,
                    Page = pagedUsers.Page,
                    PageSize = pagedUsers.PageSize
                };

                return new ApiResponse<PaginatedResponse<UserDto>>
                {
                    Success = true,
                    Data = response,
                    Message = "Users retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<PaginatedResponse<UserDto>>
                {
                    Success = false,
                    Message = "Error retrieving users",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<UserDto>> GetUserByIdAsync(int id)
        {
            try
            {
                var user = await _userRepository.GetWithDetailsAsync(id);
                if (user == null)
                {
                    return new ApiResponse<UserDto>
                    {
                        Success = false,
                        Message = "User not found"
                    };
                }

                var userDto = _mapper.Map<UserDto>(user);
                return new ApiResponse<UserDto>
                {
                    Success = true,
                    Data = userDto,
                    Message = "User retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<UserDto>
                {
                    Success = false,
                    Message = "Error retrieving user",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<UserDto>> GetUserByUsernameAsync(string username)
        {
            try
            {
                var user = await _userRepository.GetByUsernameAsync(username);
                if (user == null)
                {
                    return new ApiResponse<UserDto>
                    {
                        Success = false,
                        Message = "User not found"
                    };
                }

                var userWithDetails = await _userRepository.GetWithDetailsAsync(user.Id);
                var userDto = _mapper.Map<UserDto>(userWithDetails);
                return new ApiResponse<UserDto>
                {
                    Success = true,
                    Data = userDto,
                    Message = "User retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<UserDto>
                {
                    Success = false,
                    Message = "Error retrieving user",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<UserDto>> CreateUserAsync(CreateUserDto createDto)
        {
            try
            {
                var user = _mapper.Map<User>(createDto);
                user.CreatedAt = DateTime.UtcNow;
                user.UpdatedAt = DateTime.UtcNow;

                var createdUser = await _userRepository.AddAsync(user);
                
                await _userPermissionIndexRepository.RebuildIndexForUserAsync(createdUser.Id);
                
                var result = await _userRepository.GetWithDetailsAsync(createdUser.Id);
                var userDto = _mapper.Map<UserDto>(result);

                return new ApiResponse<UserDto>
                {
                    Success = true,
                    Data = userDto,
                    Message = "User created successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<UserDto>
                {
                    Success = false,
                    Message = "Error creating user",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<UserDto>> UpdateUserAsync(int id, UpdateUserDto updateDto)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(id);
                if (user == null)
                {
                    return new ApiResponse<UserDto>
                    {
                        Success = false,
                        Message = "User not found"
                    };
                }

                _mapper.Map(updateDto, user);
                user.UpdatedAt = DateTime.UtcNow;

                await _userRepository.UpdateAsync(user);
                var result = await _userRepository.GetWithDetailsAsync(id);
                var userDto = _mapper.Map<UserDto>(result);

                return new ApiResponse<UserDto>
                {
                    Success = true,
                    Data = userDto,
                    Message = "User updated successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<UserDto>
                {
                    Success = false,
                    Message = "Error updating user",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<bool>> DeleteUserAsync(int id)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(id);
                if (user == null)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "User not found"
                    };
                }

                await _userRepository.DeleteAsync(id);

                return new ApiResponse<bool>
                {
                    Success = true,
                    Data = true,
                    Message = "User deleted successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Error deleting user",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<bool>> AssignDirectPermissionsToUserAsync(int userId, AssignPermissionsToUserDto assignDto)
        {
            try
            {
                await _userRepository.AssignDirectPermissionsAsync(userId, assignDto.PermissionIds);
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

        public async Task<ApiResponse<bool>> RemoveDirectPermissionsFromUserAsync(int userId, List<int> permissionIds)
        {
            try
            {
                await _userRepository.RemoveDirectPermissionsAsync(userId, permissionIds);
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

        public async Task<ApiResponse<bool>> AssignPermissionGroupsToUserAsync(int userId, AssignPermissionGroupsToUserDto assignDto)
        {
            try
            {
                await _userRepository.AssignPermissionGroupsAsync(userId, assignDto.PermissionGroupIds);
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

        public async Task<ApiResponse<bool>> RemovePermissionGroupsFromUserAsync(int userId, List<int> permissionGroupIds)
        {
            try
            {
                await _userRepository.RemovePermissionGroupsAsync(userId, permissionGroupIds);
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

        public async Task<ApiResponse<bool>> AssignUserGroupsToUserAsync(int userId, AssignUserGroupsToUserDto assignDto)
        {
            try
            {
                await _userRepository.AssignUserGroupsAsync(userId, assignDto.UserGroupIds);
                return new ApiResponse<bool>
                {
                    Success = true,
                    Data = true,
                    Message = "User groups assigned successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Error assigning user groups",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<bool>> RemoveUserGroupsFromUserAsync(int userId, List<int> userGroupIds)
        {
            try
            {
                await _userRepository.RemoveUserGroupsAsync(userId, userGroupIds);
                return new ApiResponse<bool>
                {
                    Success = true,
                    Data = true,
                    Message = "User groups removed successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Error removing user groups",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<PermissionCheckResultDto>> CheckUserPermissionAsync(PermissionCheckDto checkDto)
        {
            try
            {
                var hasPermission = await _userPermissionIndexRepository.HasPermissionAsync(checkDto.UserId, checkDto.PermissionName);
                
                return new ApiResponse<PermissionCheckResultDto>
                {
                    Success = true,
                    Data = new PermissionCheckResultDto
                    {
                        HasPermission = hasPermission,
                        PermissionName = checkDto.PermissionName
                    },
                    Message = "Permission check completed successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<PermissionCheckResultDto>
                {
                    Success = false,
                    Message = "Error checking permission",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<BulkPermissionCheckResultDto>> CheckUserPermissionsAsync(BulkPermissionCheckDto checkDto)
        {
            try
            {
                var results = await _userPermissionIndexRepository.HasPermissionsAsync(checkDto.UserId, checkDto.PermissionNames);
                
                var permissionResults = results.Select(kvp => new PermissionCheckResultDto
                {
                    PermissionName = kvp.Key,
                    HasPermission = kvp.Value
                }).ToList();

                return new ApiResponse<BulkPermissionCheckResultDto>
                {
                    Success = true,
                    Data = new BulkPermissionCheckResultDto
                    {
                        UserId = checkDto.UserId,
                        Results = permissionResults
                    },
                    Message = "Bulk permission check completed successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<BulkPermissionCheckResultDto>
                {
                    Success = false,
                    Message = "Error checking permissions",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<IEnumerable<string>>> GetUserEffectivePermissionsAsync(int userId)
        {
            try
            {
                var permissions = await _userPermissionIndexRepository.GetUserPermissionsAsync(userId);
                
                return new ApiResponse<IEnumerable<string>>
                {
                    Success = true,
                    Data = permissions,
                    Message = "User effective permissions retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<string>>
                {
                    Success = false,
                    Message = "Error retrieving user effective permissions",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<bool>> RebuildUserPermissionIndexAsync(int userId)
        {
            try
            {
                await _userPermissionIndexRepository.RebuildIndexForUserAsync(userId);
                
                return new ApiResponse<bool>
                {
                    Success = true,
                    Data = true,
                    Message = "User permission index rebuilt successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Error rebuilding user permission index",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<bool>> RebuildAllPermissionIndexesAsync()
        {
            try
            {
                await _userPermissionIndexRepository.RebuildAllIndexesAsync();
                
                return new ApiResponse<bool>
                {
                    Success = true,
                    Data = true,
                    Message = "All permission indexes rebuilt successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Error rebuilding permission indexes",
                    Errors = new List<string> { ex.Message }
                };
            }
        }
    }
}