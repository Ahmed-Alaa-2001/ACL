using Microsoft.AspNetCore.Mvc;
using ACL.DTOs;
using ACL.Services.Interfaces;

namespace ACL.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InvoicesController : ControllerBase
    {
        private readonly IInvoiceService _invoiceService;

        public InvoicesController(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<InvoiceDto>>>> GetAllInvoices([FromHeader(Name = "X-User-Id")] int currentUserId)
        {
            var response = await _invoiceService.GetAllInvoicesAsync(currentUserId);

            if (!response.Success)
                return StatusCode(403, response);

            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteInvoice(
            int id,
            [FromHeader(Name = "X-User-Id")] int currentUserId)
        {
            var response = await _invoiceService.DeleteInvoiceAsync(id, currentUserId);

            if (!response.Success)
            {
                if (response.Message.Contains("not found"))
                    return NotFound(response);
                if (response.Message.Contains("Access denied"))
                    return StatusCode(403, response);
                return BadRequest(response);
            }

            return Ok(response);
        }
        
        [HttpGet("paged")]
        public async Task<ActionResult<ApiResponse<PaginatedResponse<InvoiceDto>>>> GetPagedInvoices(
            [FromQuery] PaginationQuery query, 
            [FromHeader(Name = "X-User-Id")] int currentUserId)
        {
            var response = await _invoiceService.GetPagedInvoicesAsync(query, currentUserId);
            
            if (!response.Success)
                return StatusCode(403, response);
                
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<InvoiceDto>>> GetInvoiceById(
            int id, 
            [FromHeader(Name = "X-User-Id")] int currentUserId)
        {
            var response = await _invoiceService.GetInvoiceByIdAsync(id, currentUserId);
            
            if (!response.Success)
            {
                if (response.Message.Contains("not found"))
                    return NotFound(response);
                return StatusCode(403, response);
            }
                
            return Ok(response);
        }

        [HttpGet("by-number/{invoiceNumber}")]
        public async Task<ActionResult<ApiResponse<InvoiceDto>>> GetInvoiceByNumber(
            string invoiceNumber, 
            [FromHeader(Name = "X-User-Id")] int currentUserId)
        {
            var response = await _invoiceService.GetInvoiceByNumberAsync(invoiceNumber, currentUserId);
            
            if (!response.Success)
            {
                if (response.Message.Contains("not found"))
                    return NotFound(response);
                return StatusCode(403, response);
            }
                
            return Ok(response);
        }

  
        [HttpGet("my-invoices")]
        public async Task<ActionResult<ApiResponse<IEnumerable<InvoiceDto>>>> GetMyInvoices(
            [FromHeader(Name = "X-User-Id")] int currentUserId)
        {
            var response = await _invoiceService.GetMyInvoicesAsync(currentUserId);
            
            if (!response.Success)
                return StatusCode(403, response);
                
            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<InvoiceDto>>> CreateInvoice(
            [FromBody] CreateInvoiceDto createDto, 
            [FromHeader(Name = "X-User-Id")] int currentUserId)
        {
            var response = await _invoiceService.CreateInvoiceAsync(createDto, currentUserId);
            
            if (!response.Success)
            {
                if (response.Message.Contains("Access denied"))
                    return StatusCode(403, response);
                return BadRequest(response);
            }
                
            return CreatedAtAction(nameof(GetInvoiceById), new { id = response.Data.Id, currentUserId }, response);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<InvoiceDto>>> UpdateInvoice(
            int id,
            [FromBody] UpdateInvoiceDto updateDto,
            [FromHeader(Name = "X-User-Id")] int currentUserId)
        {
            var response = await _invoiceService.UpdateInvoiceAsync(id, updateDto, currentUserId);

            if (!response.Success)
            {
                if (response.Message.Contains("not found"))
                    return NotFound(response);
                if (response.Message.Contains("Access denied"))
                    return StatusCode(403, response);
                return BadRequest(response);
            }

            return Ok(response);
        }
    }
}
