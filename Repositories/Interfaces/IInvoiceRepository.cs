using ACL.Models;
using ACL.DTOs;

namespace ACL.Repositories.Interfaces
{
    public interface IInvoiceRepository : IGenericRepository<Invoice>
    {
        Task<Invoice> GetByInvoiceNumberAsync(string invoiceNumber);
        Task<IEnumerable<Invoice>> GetByCustomerIdAsync(int customerId);
        Task<IEnumerable<Invoice>> GetByStatusAsync(InvoiceStatus status);
        Task<IEnumerable<Invoice>> GetByCreatedByUserIdAsync(int userId);
        Task<PaginatedResponse<Invoice>> GetPagedWithUserAsync(PaginationQuery query);
        Task<string> GenerateInvoiceNumberAsync();
    }
}
