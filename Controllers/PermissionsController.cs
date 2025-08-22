using Microsoft.AspNetCore.Mvc;
using ACL.DTOs;
using ACL.Services.Interfaces;

namespace ACL.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PermissionsController : ControllerBase
    {
        private readonly IPermissionService _permissionService;

        public PermissionsController(IPermissionService permissionService)
        {
            _permissionService = permissionService;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<PermissionDto>>>> GetAllPermissions()
        {
            var response = await _permissionService.GetAllPermissionsAsync();
            return Ok(response);
        }

        [HttpGet("paged")]
        public async Task<ActionResult<ApiResponse<PaginatedResponse<PermissionDto>>>> GetPagedPermissions([FromQuery] PaginationQuery query)
        {
            var response = await _permissionService.GetPagedPermissionsAsync(query);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<PermissionDto>>> GetPermissionById(int id)
        {
            var response = await _permissionService.GetPermissionByIdAsync(id);
            if (!response.Success)
                return NotFound(response);
            return Ok(response);
        }

        [HttpGet("by-name/{name}")]
        public async Task<ActionResult<ApiResponse<PermissionDto>>> GetPermissionByName(string name)
        {
            var response = await _permissionService.GetPermissionByNameAsync(name);
            if (!response.Success)
                return NotFound(response);
            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<PermissionDto>>> CreatePermission([FromBody] CreatePermissionDto createDto)
        {
            var response = await _permissionService.CreatePermissionAsync(createDto);
            if (!response.Success)
                return BadRequest(response);
            return CreatedAtAction(nameof(GetPermissionById), new { id = response.Data.Id }, response);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<PermissionDto>>> UpdatePermission(int id, [FromBody] UpdatePermissionDto updateDto)
        {
            var response = await _permissionService.UpdatePermissionAsync(id, updateDto);
            if (!response.Success)
                return NotFound(response);
            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeletePermission(int id)
        {
            var response = await _permissionService.DeletePermissionAsync(id);
            if (!response.Success)
                return NotFound(response);
            return Ok(response);
        }
    }
}
