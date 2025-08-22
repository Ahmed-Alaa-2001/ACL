using Microsoft.EntityFrameworkCore;
using ACL.Data;
using ACL.Models;
using ACL.DTOs;
using ACL.Repositories.Interfaces;

namespace ACL.Repositories
{
    public class InvoiceRepository : GenericRepository<Invoice>, IInvoiceRepository
    {
        public InvoiceRepository(ACLDbContext context) : base(context) { }

        public async Task<Invoice> GetByInvoiceNumberAsync(string invoiceNumber)
        {
            return await _dbSet
                .Include(i => i.CreatedByUser)
                .FirstOrDefaultAsync(i => i.InvoiceNumber == invoiceNumber);
        }

        public async Task<IEnumerable<Invoice>> GetByCustomerIdAsync(int customerId)
        {
            return await _dbSet
                .Include(i => i.CreatedByUser)
                .Where(i => i.CustomerId == customerId)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Invoice>> GetByStatusAsync(InvoiceStatus status)
        {
            return await _dbSet
                .Include(i => i.CreatedByUser)
                .Where(i => i.Status == status)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Invoice>> GetByCreatedByUserIdAsync(int userId)
        {
            return await _dbSet
                .Include(i => i.CreatedByUser)
                .Where(i => i.CreatedByUserId == userId)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();
        }

        public async Task<PaginatedResponse<Invoice>> GetPagedWithUserAsync(PaginationQuery query)
        {
            var queryable = _dbSet.Include(i => i.CreatedByUser).AsQueryable();

            if (!string.IsNullOrEmpty(query.Search))
            {
                queryable = queryable.Where(i => 
                    i.InvoiceNumber.Contains(query.Search) ||
                    i.CustomerName.Contains(query.Search) ||
                    i.Description.Contains(query.Search));
            }

            var totalCount = await queryable.CountAsync();

            var items = await queryable
                .OrderByDescending(i => i.CreatedAt)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            return new PaginatedResponse<Invoice>
            {
                Data = items,
                TotalCount = totalCount,
                Page = query.Page,
                PageSize = query.PageSize
            };
        }

        public async Task<string> GenerateInvoiceNumberAsync()
        {
            var year = DateTime.Now.Year;
            var prefix = $"INV-{year}-";
            
            var lastInvoice = await _dbSet
                .Where(i => i.InvoiceNumber.StartsWith(prefix))
                .OrderByDescending(i => i.InvoiceNumber)
                .FirstOrDefaultAsync();

            if (lastInvoice == null)
            {
                return $"{prefix}0001";
            }

            var lastNumber = lastInvoice.InvoiceNumber.Substring(prefix.Length);
            if (int.TryParse(lastNumber, out var number))
            {
                return $"{prefix}{(number + 1):D4}";
            }

            return $"{prefix}0001";
        }

        public override async Task<Invoice> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(i => i.CreatedByUser)
                .FirstOrDefaultAsync(i => i.Id == id);
        }
    }
}
