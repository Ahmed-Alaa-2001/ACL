using ACL.DTOs;

namespace ACL.Services.Interfaces
{
    public interface IInvoiceService
    {
        Task<ApiResponse<IEnumerable<InvoiceDto>>> GetAllInvoicesAsync(int currentUserId);
        Task<ApiResponse<PaginatedResponse<InvoiceDto>>> GetPagedInvoicesAsync(PaginationQuery query, int currentUserId);
        Task<ApiResponse<InvoiceDto>> GetInvoiceByIdAsync(int id, int currentUserId);
        Task<ApiResponse<InvoiceDto>> GetInvoiceByNumberAsync(string invoiceNumber, int currentUserId);
        Task<ApiResponse<InvoiceDto>> CreateInvoiceAsync(CreateInvoiceDto createDto, int currentUserId);
        Task<ApiResponse<InvoiceDto>> UpdateInvoiceAsync(int id, UpdateInvoiceDto updateDto, int currentUserId);
        Task<ApiResponse<bool>> DeleteInvoiceAsync(int id, int currentUserId);
        Task<ApiResponse<IEnumerable<InvoiceDto>>> GetMyInvoicesAsync(int currentUserId);
    }
}

