using AutoMapper;
using ACL.DTOs;
using ACL.Models;
using ACL.Repositories.Interfaces;
using ACL.Services.Interfaces;

namespace ACL.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IPermissionCheckService _permissionCheckService;
        private readonly IMapper _mapper;

        private const string INVOICE_READ = "invoice.read";
        private const string INVOICE_WRITE = "invoice.write";
        private const string INVOICE_DELETE = "invoice.delete";
        private const string INVOICE_READ_ALL = "invoice.read.all";
        private const string INVOICE_ADMIN = "invoice.admin";

        public InvoiceService(
            IInvoiceRepository invoiceRepository,
            IPermissionCheckService permissionCheckService,
            IMapper mapper)
        {
            _invoiceRepository = invoiceRepository;
            _permissionCheckService = permissionCheckService;
            _mapper = mapper;
        }

        public async Task<ApiResponse<IEnumerable<InvoiceDto>>> GetAllInvoicesAsync(int currentUserId)
        {
            var permissions = await _permissionCheckService.UserHasPermissionsAsync(currentUserId, INVOICE_READ_ALL, INVOICE_ADMIN);
            
            if (!permissions[INVOICE_READ_ALL] && !permissions[INVOICE_ADMIN])
            {
                return new ApiResponse<IEnumerable<InvoiceDto>>
                {
                    Success = false,
                    Message = "Access denied. You can only view your own invoices.",
                    Errors = new List<string> { "Insufficient permissions to view all invoices" }
                };
            }

            try
            {
                var invoices = await _invoiceRepository.GetAllAsync();
                var invoiceDtos = _mapper.Map<IEnumerable<InvoiceDto>>(invoices);
                
                return new ApiResponse<IEnumerable<InvoiceDto>>
                {
                    Success = true,
                    Data = invoiceDtos,
                    Message = "Invoices retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<InvoiceDto>>
                {
                    Success = false,
                    Message = "Error retrieving invoices",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<PaginatedResponse<InvoiceDto>>> GetPagedInvoicesAsync(PaginationQuery query, int currentUserId)
        {
            var permissions = await _permissionCheckService.UserHasPermissionsAsync(currentUserId, INVOICE_READ, INVOICE_READ_ALL, INVOICE_ADMIN);
            
            if (!permissions[INVOICE_READ] && !permissions[INVOICE_READ_ALL] && !permissions[INVOICE_ADMIN])
            {
                return new ApiResponse<PaginatedResponse<InvoiceDto>>
                {
                    Success = false,
                    Message = "Access denied. Required permission: invoice.read",
                    Errors = new List<string> { "Insufficient permissions" }
                };
            }

            try
            {
                var pagedInvoices = await _invoiceRepository.GetPagedWithUserAsync(query);
                var invoiceDtos = _mapper.Map<List<InvoiceDto>>(pagedInvoices.Data);
                
                if (!permissions[INVOICE_READ_ALL] && !permissions[INVOICE_ADMIN])
                {
                    invoiceDtos = invoiceDtos.Where(i => i.CreatedByUserId == currentUserId).ToList();
                }

                var response = new PaginatedResponse<InvoiceDto>
                {
                    Data = invoiceDtos,
                    TotalCount = invoiceDtos.Count,
                    Page = query.Page,
                    PageSize = query.PageSize
                };

                return new ApiResponse<PaginatedResponse<InvoiceDto>>
                {
                    Success = true,
                    Data = response,
                    Message = "Invoices retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<PaginatedResponse<InvoiceDto>>
                {
                    Success = false,
                    Message = "Error retrieving invoices",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<InvoiceDto>> GetInvoiceByIdAsync(int id, int currentUserId)
        {
            try
            {
                var invoice = await _invoiceRepository.GetByIdAsync(id);
                if (invoice == null)
                {
                    return new ApiResponse<InvoiceDto>
                    {
                        Success = false,
                        Message = "Invoice not found"
                    };
                }

                var permissions = await _permissionCheckService.UserHasPermissionsAsync(currentUserId, INVOICE_READ, INVOICE_READ_ALL, INVOICE_ADMIN);
                
                bool canRead = permissions[INVOICE_READ_ALL] || permissions[INVOICE_ADMIN] || 
                              (permissions[INVOICE_READ] && invoice.CreatedByUserId == currentUserId);

                if (!canRead)
                {
                    return new ApiResponse<InvoiceDto>
                    {
                        Success = false,
                        Message = "Access denied. You can only view your own invoices.",
                        Errors = new List<string> { "Insufficient permissions" }
                    };
                }

                var invoiceDto = _mapper.Map<InvoiceDto>(invoice);
                return new ApiResponse<InvoiceDto>
                {
                    Success = true,
                    Data = invoiceDto,
                    Message = "Invoice retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<InvoiceDto>
                {
                    Success = false,
                    Message = "Error retrieving invoice",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<InvoiceDto>> GetInvoiceByNumberAsync(string invoiceNumber, int currentUserId)
        {
            // Check read permission first
            return await _permissionCheckService.CheckPermissionAsync(currentUserId, INVOICE_READ, async () =>
            {
                try
                {
                    var invoice = await _invoiceRepository.GetByInvoiceNumberAsync(invoiceNumber);
                    if (invoice == null)
                    {
                        return new ApiResponse<InvoiceDto>
                        {
                            Success = false,
                            Message = "Invoice not found"
                        };
                    }

                    // Check if user can view this specific invoice
                    var permissions = await _permissionCheckService.UserHasPermissionsAsync(currentUserId, INVOICE_READ_ALL, INVOICE_ADMIN);
                    
                    if (!permissions[INVOICE_READ_ALL] && !permissions[INVOICE_ADMIN] && invoice.CreatedByUserId != currentUserId)
                    {
                        return new ApiResponse<InvoiceDto>
                        {
                            Success = false,
                            Message = "Access denied. You can only view your own invoices."
                        };
                    }

                    var invoiceDto = _mapper.Map<InvoiceDto>(invoice);
                    return new ApiResponse<InvoiceDto>
                    {
                        Success = true,
                        Data = invoiceDto,
                        Message = "Invoice retrieved successfully"
                    };
                }
                catch (Exception ex)
                {
                    return new ApiResponse<InvoiceDto>
                    {
                        Success = false,
                        Message = "Error retrieving invoice",
                        Errors = new List<string> { ex.Message }
                    };
                }
            });
        }

        public async Task<ApiResponse<InvoiceDto>> CreateInvoiceAsync(CreateInvoiceDto createDto, int currentUserId)
        {
            // Check write permission
            return await _permissionCheckService.CheckPermissionAsync(currentUserId, INVOICE_WRITE, async () =>
            {
                try
                {
                    var invoice = _mapper.Map<Invoice>(createDto);
                    invoice.InvoiceNumber = await _invoiceRepository.GenerateInvoiceNumberAsync();
                    invoice.CreatedByUserId = currentUserId;
                    invoice.CreatedAt = DateTime.UtcNow;
                    invoice.UpdatedAt = DateTime.UtcNow;
                    invoice.Status = InvoiceStatus.Draft;

                    var createdInvoice = await _invoiceRepository.AddAsync(invoice);
                    var invoiceDto = _mapper.Map<InvoiceDto>(createdInvoice);

                    return new ApiResponse<InvoiceDto>
                    {
                        Success = true,
                        Data = invoiceDto,
                        Message = "Invoice created successfully"
                    };
                }
                catch (Exception ex)
                {
                    return new ApiResponse<InvoiceDto>
                    {
                        Success = false,
                        Message = "Error creating invoice",
                        Errors = new List<string> { ex.Message }
                    };
                }
            });
        }

        public async Task<ApiResponse<InvoiceDto>> UpdateInvoiceAsync(int id, UpdateInvoiceDto updateDto, int currentUserId)
        {
            // Check write permission
            return await _permissionCheckService.CheckPermissionAsync(currentUserId, INVOICE_WRITE, async () =>
            {
                try
                {
                    var invoice = await _invoiceRepository.GetByIdAsync(id);
                    if (invoice == null)
                    {
                        return new ApiResponse<InvoiceDto>
                        {
                            Success = false,
                            Message = "Invoice not found"
                        };
                    }

                    // Check if user can update this invoice (own invoice or admin)
                    var isAdmin = await _permissionCheckService.UserHasPermissionAsync(currentUserId, INVOICE_ADMIN);
                    
                    if (!isAdmin && invoice.CreatedByUserId != currentUserId)
                    {
                        return new ApiResponse<InvoiceDto>
                        {
                            Success = false,
                            Message = "Access denied. You can only update your own invoices."
                        };
                    }

                    // Update invoice properties
                    _mapper.Map(updateDto, invoice);
                    invoice.UpdatedAt = DateTime.UtcNow;

                    var updatedInvoice = await _invoiceRepository.UpdateAsync(invoice);
                    var invoiceDto = _mapper.Map<InvoiceDto>(updatedInvoice);

                    return new ApiResponse<InvoiceDto>
                    {
                        Success = true,
                        Data = invoiceDto,
                        Message = "Invoice updated successfully"
                    };
                }
                catch (Exception ex)
                {
                    return new ApiResponse<InvoiceDto>
                    {
                        Success = false,
                        Message = "Error updating invoice",
                        Errors = new List<string> { ex.Message }
                    };
                }
            });
        }

        public async Task<ApiResponse<bool>> DeleteInvoiceAsync(int id, int currentUserId)
        {
            // Check delete permission
            return await _permissionCheckService.CheckPermissionAsync(currentUserId, INVOICE_DELETE, async () =>
            {
                try
                {
                    var invoice = await _invoiceRepository.GetByIdAsync(id);
                    if (invoice == null)
                    {
                        return new ApiResponse<bool>
                        {
                            Success = false,
                            Message = "Invoice not found"
                        };
                    }

                    // Check if user can delete this invoice (own invoice or admin)
                    var isAdmin = await _permissionCheckService.UserHasPermissionAsync(currentUserId, INVOICE_ADMIN);
                    
                    if (!isAdmin && invoice.CreatedByUserId != currentUserId)
                    {
                        return new ApiResponse<bool>
                        {
                            Success = false,
                            Message = "Access denied. You can only delete your own invoices."
                        };
                    }

                    await _invoiceRepository.DeleteAsync(id);

                    return new ApiResponse<bool>
                    {
                        Success = true,
                        Data = true,
                        Message = "Invoice deleted successfully"
                    };
                }
                catch (Exception ex)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Error deleting invoice",
                        Errors = new List<string> { ex.Message }
                    };
                }
            });
        }

        public async Task<ApiResponse<IEnumerable<InvoiceDto>>> GetMyInvoicesAsync(int currentUserId)
        {
            // Check read permission
            return await _permissionCheckService.CheckPermissionAsync(currentUserId, INVOICE_READ, async () =>
            {
                try
                {
                    var invoices = await _invoiceRepository.GetByCreatedByUserIdAsync(currentUserId);
                    var invoiceDtos = _mapper.Map<IEnumerable<InvoiceDto>>(invoices);
                    
                    return new ApiResponse<IEnumerable<InvoiceDto>>
                    {
                        Success = true,
                        Data = invoiceDtos,
                        Message = "Your invoices retrieved successfully"
                    };
                }
                catch (Exception ex)
                {
                    return new ApiResponse<IEnumerable<InvoiceDto>>
                    {
                        Success = false,
                        Message = "Error retrieving your invoices",
                        Errors = new List<string> { ex.Message }
                    };
                }
            });
        }
    }
}
