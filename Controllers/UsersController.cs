using Microsoft.AspNetCore.Mvc;
using ACL.DTOs;
using ACL.Services.Interfaces;

namespace ACL.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<UserDto>>>> GetAllUsers()
        {
            var response = await _userService.GetAllUsersAsync();
            return Ok(response);
        }

        [HttpGet("paged")]
        public async Task<ActionResult<ApiResponse<PaginatedResponse<UserDto>>>> GetPagedUsers([FromQuery] PaginationQuery query)
        {
            var response = await _userService.GetPagedUsersAsync(query);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<UserDto>>> GetUserById(int id)
        {
            var response = await _userService.GetUserByIdAsync(id);
            if (!response.Success)
                return NotFound(response);
            return Ok(response);
        }

        [HttpGet("by-username/{username}")]
        public async Task<ActionResult<ApiResponse<UserDto>>> GetUserByUsername(string username)
        {
            var response = await _userService.GetUserByUsernameAsync(username);
            if (!response.Success)
                return NotFound(response);
            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<UserDto>>> CreateUser([FromBody] CreateUserDto createDto)
        {
            var response = await _userService.CreateUserAsync(createDto);
            if (!response.Success)
                return BadRequest(response);
            return CreatedAtAction(nameof(GetUserById), new { id = response.Data.Id }, response);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<UserDto>>> UpdateUser(int id, [FromBody] UpdateUserDto updateDto)
        {
            var response = await _userService.UpdateUserAsync(id, updateDto);
            if (!response.Success)
                return NotFound(response);
            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteUser(int id)
        {
            var response = await _userService.DeleteUserAsync(id);
            if (!response.Success)
                return NotFound(response);
            return Ok(response);
        }

        [HttpPost("{id}/permissions")]
        public async Task<ActionResult<ApiResponse<bool>>> AssignDirectPermissionsToUser(int id, [FromBody] AssignPermissionsToUserDto assignDto)
        {
            var response = await _userService.AssignDirectPermissionsToUserAsync(id, assignDto);
            if (!response.Success)
                return BadRequest(response);
            return Ok(response);
        }

        [HttpDelete("{id}/permissions")]
        public async Task<ActionResult<ApiResponse<bool>>> RemoveDirectPermissionsFromUser(int id, [FromBody] List<int> permissionIds)
        {
            var response = await _userService.RemoveDirectPermissionsFromUserAsync(id, permissionIds);
            if (!response.Success)
                return BadRequest(response);
            return Ok(response);
        }

        [HttpPost("{id}/permission-groups")]
        public async Task<ActionResult<ApiResponse<bool>>> AssignPermissionGroupsToUser(int id, [FromBody] AssignPermissionGroupsToUserDto assignDto)
        {
            var response = await _userService.AssignPermissionGroupsToUserAsync(id, assignDto);
            if (!response.Success)
                return BadRequest(response);
            return Ok(response);
        }

        [HttpDelete("{id}/permission-groups")]
        public async Task<ActionResult<ApiResponse<bool>>> RemovePermissionGroupsFromUser(int id, [FromBody] List<int> permissionGroupIds)
        {
            var response = await _userService.RemovePermissionGroupsFromUserAsync(id, permissionGroupIds);
            if (!response.Success)
                return BadRequest(response);
            return Ok(response);
        }

        [HttpPost("{id}/user-groups")]
        public async Task<ActionResult<ApiResponse<bool>>> AssignUserGroupsToUser(int id, [FromBody] AssignUserGroupsToUserDto assignDto)
        {
            var response = await _userService.AssignUserGroupsToUserAsync(id, assignDto);
            if (!response.Success)
                return BadRequest(response);
            return Ok(response);
        }

        [HttpDelete("{id}/user-groups")]
        public async Task<ActionResult<ApiResponse<bool>>> RemoveUserGroupsFromUser(int id, [FromBody] List<int> userGroupIds)
        {
            var response = await _userService.RemoveUserGroupsFromUserAsync(id, userGroupIds);
            if (!response.Success)
                return BadRequest(response);
            return Ok(response);
        }

        [HttpPost("check-permission")]
        public async Task<ActionResult<ApiResponse<PermissionCheckResultDto>>> CheckUserPermission([FromBody] PermissionCheckDto checkDto)
        {
            var response = await _userService.CheckUserPermissionAsync(checkDto);
            return Ok(response);
        }

        [HttpPost("check-permissions")]
        public async Task<ActionResult<ApiResponse<BulkPermissionCheckResultDto>>> CheckUserPermissions([FromBody] BulkPermissionCheckDto checkDto)
        {
            var response = await _userService.CheckUserPermissionsAsync(checkDto);
            return Ok(response);
        }

        [HttpGet("{id}/effective-permissions")]
        public async Task<ActionResult<ApiResponse<IEnumerable<string>>>> GetUserEffectivePermissions(int id)
        {
            var response = await _userService.GetUserEffectivePermissionsAsync(id);
            if (!response.Success)
                return NotFound(response);
            return Ok(response);
        }

        [HttpPost("{id}/rebuild-permission-index")]
        public async Task<ActionResult<ApiResponse<bool>>> RebuildUserPermissionIndex(int id)
        {
            var response = await _userService.RebuildUserPermissionIndexAsync(id);
            if (!response.Success)
                return BadRequest(response);
            return Ok(response);
        }

        [HttpPost("rebuild-all-permission-indexes")]
        public async Task<ActionResult<ApiResponse<bool>>> RebuildAllPermissionIndexes()
        {
            var response = await _userService.RebuildAllPermissionIndexesAsync();
            if (!response.Success)
                return BadRequest(response);
            return Ok(response);
        }
    }
}
