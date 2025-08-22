using Microsoft.EntityFrameworkCore;
using ACL.Data;
using ACL.Models;
using ACL.Repositories.Interfaces;

namespace ACL.Repositories
{
    public class UserPermissionIndexRepository : GenericRepository<UserPermissionIndex>, IUserPermissionIndexRepository
    {
        public UserPermissionIndexRepository(ACLDbContext context) : base(context) { }

        public async Task RebuildIndexForUserAsync(int userId)
        {
            await ClearUserIndexAsync(userId);

            var effectivePermissions = await GetEffectivePermissionsForUser(userId);
            
            var newIndexEntries = effectivePermissions.Select(permission => new UserPermissionIndex
            {
                UserId = userId,
                PermissionId = permission.Id,
                PermissionName = permission.Name,
                ComputedAt = DateTime.UtcNow
            });

            await _context.UserPermissionIndexes.AddRangeAsync(newIndexEntries);
            await _context.SaveChangesAsync();
        }

        public async Task RebuildAllIndexesAsync()
        {
            _context.UserPermissionIndexes.RemoveRange(_context.UserPermissionIndexes);
            
            var userIds = await _context.Users.Select(u => u.Id).ToListAsync();
            
            foreach (var userId in userIds)
            {
                var effectivePermissions = await GetEffectivePermissionsForUser(userId);
                
                var newIndexEntries = effectivePermissions.Select(permission => new UserPermissionIndex
                {
                    UserId = userId,
                    PermissionId = permission.Id,
                    PermissionName = permission.Name,
                    ComputedAt = DateTime.UtcNow
                });

                await _context.UserPermissionIndexes.AddRangeAsync(newIndexEntries);
            }
            
            await _context.SaveChangesAsync();
        }

        public async Task<bool> HasPermissionAsync(int userId, string permissionName)
        {
            return await _context.UserPermissionIndexes
                .AnyAsync(upi => upi.UserId == userId && upi.PermissionName == permissionName);
        }

        public async Task<Dictionary<string, bool>> HasPermissionsAsync(int userId, IEnumerable<string> permissionNames)
        {
            var userPermissions = await _context.UserPermissionIndexes
                .Where(upi => upi.UserId == userId && permissionNames.Contains(upi.PermissionName))
                .Select(upi => upi.PermissionName)
                .ToListAsync();

            return permissionNames.ToDictionary(
                permissionName => permissionName,
                permissionName => userPermissions.Contains(permissionName)
            );
        }

        public async Task<IEnumerable<string>> GetUserPermissionsAsync(int userId)
        {
            return await _context.UserPermissionIndexes
                .Where(upi => upi.UserId == userId)
                .Select(upi => upi.PermissionName)
                .OrderBy(name => name)
                .ToListAsync();
        }

        public async Task ClearUserIndexAsync(int userId)
        {
            var existingIndex = await _context.UserPermissionIndexes
                .Where(upi => upi.UserId == userId)
                .ToListAsync();
            
            _context.UserPermissionIndexes.RemoveRange(existingIndex);
            await _context.SaveChangesAsync();
        }

        private async Task<List<Permission>> GetEffectivePermissionsForUser(int userId)
        {
            var permissions = new HashSet<Permission>();

            var directPermissions = await _context.UserPermissions
                .Where(up => up.UserId == userId)
                .Include(up => up.Permission)
                .Select(up => up.Permission)
                .ToListAsync();
            foreach (var permission in directPermissions)
                permissions.Add(permission);

            var userPermissionGroups = await _context.UserPermissionGroups
                .Where(upg => upg.UserId == userId)
                .Include(upg => upg.PermissionGroup)
                .ThenInclude(pg => pg.PermissionGroupPermissions)
                .ThenInclude(pgp => pgp.Permission)
                .SelectMany(upg => upg.PermissionGroup.PermissionGroupPermissions)
                .Select(pgp => pgp.Permission)
                .ToListAsync();
            foreach (var permission in userPermissionGroups)
                permissions.Add(permission);

            var userGroupPermissions = await _context.UserUserGroups
                .Where(uug => uug.UserId == userId)
                .Include(uug => uug.UserGroup)
                .ThenInclude(ug => ug.UserGroupPermissions)
                .ThenInclude(ugp => ugp.Permission)
                .SelectMany(uug => uug.UserGroup.UserGroupPermissions)
                .Select(ugp => ugp.Permission)
                .ToListAsync();
            foreach (var permission in userGroupPermissions)
                permissions.Add(permission);

            var userGroupPermissionGroups = await _context.UserUserGroups
                .Where(uug => uug.UserId == userId)
                .Include(uug => uug.UserGroup)
                .ThenInclude(ug => ug.UserGroupPermissionGroups)
                .ThenInclude(ugpg => ugpg.PermissionGroup)
                .ThenInclude(pg => pg.PermissionGroupPermissions)
                .ThenInclude(pgp => pgp.Permission)
                .SelectMany(uug => uug.UserGroup.UserGroupPermissionGroups)
                .SelectMany(ugpg => ugpg.PermissionGroup.PermissionGroupPermissions)
                .Select(pgp => pgp.Permission)
                .ToListAsync();
            foreach (var permission in userGroupPermissionGroups)
                permissions.Add(permission);

            return permissions.ToList();
        }
    }
}