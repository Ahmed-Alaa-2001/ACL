using Microsoft.AspNetCore.Mvc;
using ACL.DTOs;
using ACL.Services.Interfaces;

namespace ACL.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PermissionGroupsController : ControllerBase
    {
        private readonly IPermissionGroupService _permissionGroupService;

        public PermissionGroupsController(IPermissionGroupService permissionGroupService)
        {
            _permissionGroupService = permissionGroupService;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<PermissionGroupDto>>>> GetAllPermissionGroups()
        {
            var response = await _permissionGroupService.GetAllPermissionGroupsAsync();
            return Ok(response);
        }

        [HttpGet("paged")]
        public async Task<ActionResult<ApiResponse<PaginatedResponse<PermissionGroupDto>>>> GetPagedPermissionGroups([FromQuery] PaginationQuery query)
        {
            var response = await _permissionGroupService.GetPagedPermissionGroupsAsync(query);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<PermissionGroupDto>>> GetPermissionGroupById(int id)
        {
            var response = await _permissionGroupService.GetPermissionGroupByIdAsync(id);
            if (!response.Success)
                return NotFound(response);
            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<PermissionGroupDto>>> CreatePermissionGroup([FromBody] CreatePermissionGroupDto createDto)
        {
            var response = await _permissionGroupService.CreatePermissionGroupAsync(createDto);
            if (!response.Success)
                return BadRequest(response);
            return CreatedAtAction(nameof(GetPermissionGroupById), new { id = response.Data.Id }, response);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<PermissionGroupDto>>> UpdatePermissionGroup(int id, [FromBody] UpdatePermissionGroupDto updateDto)
        {
            var response = await _permissionGroupService.UpdatePermissionGroupAsync(id, updateDto);
            if (!response.Success)
                return NotFound(response);
            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeletePermissionGroup(int id)
        {
            var response = await _permissionGroupService.DeletePermissionGroupAsync(id);
            if (!response.Success)
                return NotFound(response);
            return Ok(response);
        }

        [HttpPost("{id}/permissions")]
        public async Task<ActionResult<ApiResponse<bool>>> AssignPermissionsToGroup(int id, [FromBody] AssignPermissionsToGroupDto assignDto)
        {
            var response = await _permissionGroupService.AssignPermissionsToGroupAsync(id, assignDto);
            if (!response.Success)
                return BadRequest(response);
            return Ok(response);
        }

        [HttpDelete("{id}/permissions")]
        public async Task<ActionResult<ApiResponse<bool>>> RemovePermissionsFromGroup(int id, [FromBody] List<int> permissionIds)
        {
            var response = await _permissionGroupService.RemovePermissionsFromGroupAsync(id, permissionIds);
            if (!response.Success)
                return BadRequest(response);
            return Ok(response);
        }
    }
}
