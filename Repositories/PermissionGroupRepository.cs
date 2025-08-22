using Microsoft.EntityFrameworkCore;
using ACL.Data;
using ACL.Models;
using ACL.Repositories.Interfaces;

namespace ACL.Repositories
{
    public class PermissionGroupRepository : GenericRepository<PermissionGroup>, IPermissionGroupRepository
    {
        public PermissionGroupRepository(ACLDbContext context) : base(context) { }

        public async Task<PermissionGroup> GetWithPermissionsAsync(int id)
        {
            return await _dbSet
                .Include(pg => pg.PermissionGroupPermissions)
                .ThenInclude(pgp => pgp.Permission)
                .FirstOrDefaultAsync(pg => pg.Id == id);
        }

        public async Task<IEnumerable<Permission>> GetPermissionsAsync(int permissionGroupId)
        {
            return await _context.PermissionGroupPermissions
                .Where(pgp => pgp.PermissionGroupId == permissionGroupId)
                .Select(pgp => pgp.Permission)
                .ToListAsync();
        }

        public async Task AssignPermissionsAsync(int permissionGroupId, IEnumerable<int> permissionIds)
        {
            var existingAssignments = await _context.PermissionGroupPermissions
                .Where(pgp => pgp.PermissionGroupId == permissionGroupId && permissionIds.Contains(pgp.PermissionId))
                .Select(pgp => pgp.PermissionId)
                .ToListAsync();

            var newPermissionIds = permissionIds.Except(existingAssignments);
            var newAssignments = newPermissionIds.Select(permissionId => new PermissionGroupPermission
            {
                PermissionGroupId = permissionGroupId,
                PermissionId = permissionId,
                AssignedAt = DateTime.UtcNow
            });

            await _context.PermissionGroupPermissions.AddRangeAsync(newAssignments);
            await _context.SaveChangesAsync();
        }

        public async Task RemovePermissionsAsync(int permissionGroupId, IEnumerable<int> permissionIds)
        {
            var assignments = await _context.PermissionGroupPermissions
                .Where(pgp => pgp.PermissionGroupId == permissionGroupId && permissionIds.Contains(pgp.PermissionId))
                .ToListAsync();

            _context.PermissionGroupPermissions.RemoveRange(assignments);
            await _context.SaveChangesAsync();
        }

        public async Task ClearPermissionsAsync(int permissionGroupId)
        {
            var assignments = await _context.PermissionGroupPermissions
                .Where(pgp => pgp.PermissionGroupId == permissionGroupId)
                .ToListAsync();

            _context.PermissionGroupPermissions.RemoveRange(assignments);
            await _context.SaveChangesAsync();
        }
    }
}