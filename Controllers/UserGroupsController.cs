using Microsoft.AspNetCore.Mvc;
using ACL.DTOs;
using ACL.Services.Interfaces;

namespace ACL.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserGroupsController : ControllerBase
    {
        private readonly IUserGroupService _userGroupService;

        public UserGroupsController(IUserGroupService userGroupService)
        {
            _userGroupService = userGroupService;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<UserGroupDto>>>> GetAllUserGroups()
        {
            var response = await _userGroupService.GetAllUserGroupsAsync();
            return Ok(response);
        }

        [HttpGet("paged")]
        public async Task<ActionResult<ApiResponse<PaginatedResponse<UserGroupDto>>>> GetPagedUserGroups([FromQuery] PaginationQuery query)
        {
            var response = await _userGroupService.GetPagedUserGroupsAsync(query);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<UserGroupDto>>> GetUserGroupById(int id)
        {
            var response = await _userGroupService.GetUserGroupByIdAsync(id);
            if (!response.Success)
                return NotFound(response);
            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<UserGroupDto>>> CreateUserGroup([FromBody] CreateUserGroupDto createDto)
        {
            var response = await _userGroupService.CreateUserGroupAsync(createDto);
            if (!response.Success)
                return BadRequest(response);
            return CreatedAtAction(nameof(GetUserGroupById), new { id = response.Data.Id }, response);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<UserGroupDto>>> UpdateUserGroup(int id, [FromBody] UpdateUserGroupDto updateDto)
        {
            var response = await _userGroupService.UpdateUserGroupAsync(id, updateDto);
            if (!response.Success)
                return NotFound(response);
            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteUserGroup(int id)
        {
            var response = await _userGroupService.DeleteUserGroupAsync(id);
            if (!response.Success)
                return NotFound(response);
            return Ok(response);
        }

        [HttpPost("{id}/users")]
        public async Task<ActionResult<ApiResponse<bool>>> AssignUsersToGroup(int id, [FromBody] AssignUsersToGroupDto assignDto)
        {
            var response = await _userGroupService.AssignUsersToGroupAsync(id, assignDto);
            if (!response.Success)
                return BadRequest(response);
            return Ok(response);
        }

        [HttpDelete("{id}/users")]
        public async Task<ActionResult<ApiResponse<bool>>> RemoveUsersFromGroup(int id, [FromBody] List<int> userIds)
        {
            var response = await _userGroupService.RemoveUsersFromGroupAsync(id, userIds);
            if (!response.Success)
                return BadRequest(response);
            return Ok(response);
        }

        [HttpPost("{id}/permissions")]
        public async Task<ActionResult<ApiResponse<bool>>> AssignPermissionsToUserGroup(int id, [FromBody] AssignPermissionsToUserGroupDto assignDto)
        {
            var response = await _userGroupService.AssignPermissionsToUserGroupAsync(id, assignDto);
            if (!response.Success)
                return BadRequest(response);
            return Ok(response);
        }

        [HttpDelete("{id}/permissions")]
        public async Task<ActionResult<ApiResponse<bool>>> RemovePermissionsFromUserGroup(int id, [FromBody] List<int> permissionIds)
        {
            var response = await _userGroupService.RemovePermissionsFromUserGroupAsync(id, permissionIds);
            if (!response.Success)
                return BadRequest(response);
            return Ok(response);
        }

        [HttpPost("{id}/permission-groups")]
        public async Task<ActionResult<ApiResponse<bool>>> AssignPermissionGroupsToUserGroup(int id, [FromBody] AssignPermissionGroupsToUserGroupDto assignDto)
        {
            var response = await _userGroupService.AssignPermissionGroupsToUserGroupAsync(id, assignDto);
            if (!response.Success)
                return BadRequest(response);
            return Ok(response);
        }

        [HttpDelete("{id}/permission-groups")]
        public async Task<ActionResult<ApiResponse<bool>>> RemovePermissionGroupsFromUserGroup(int id, [FromBody] List<int> permissionGroupIds)
        {
            var response = await _userGroupService.RemovePermissionGroupsFromUserGroupAsync(id, permissionGroupIds);
            if (!response.Success)
                return BadRequest(response);
            return Ok(response);
        }
    }
}
