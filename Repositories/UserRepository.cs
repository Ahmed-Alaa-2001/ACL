using Microsoft.EntityFrameworkCore;
using ACL.Data;
using ACL.Models;
using ACL.Repositories.Interfaces;

namespace ACL.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(ACLDbContext context) : base(context) { }

        public async Task<User> GetByUsernameAsync(string username)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<User> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User> GetWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(u => u.UserPermissions)
                .ThenInclude(up => up.Permission)
                .Include(u => u.UserPermissionGroups)
                .ThenInclude(upg => upg.PermissionGroup)
                .ThenInclude(pg => pg.PermissionGroupPermissions)
                .ThenInclude(pgp => pgp.Permission)
                .Include(u => u.UserUserGroups)
                .ThenInclude(uug => uug.UserGroup)
                .ThenInclude(ug => ug.UserGroupPermissions)
                .ThenInclude(ugp => ugp.Permission)
                .Include(u => u.UserUserGroups)
                .ThenInclude(uug => uug.UserGroup)
                .ThenInclude(ug => ug.UserGroupPermissionGroups)
                .ThenInclude(ugpg => ugpg.PermissionGroup)
                .ThenInclude(pg => pg.PermissionGroupPermissions)
                .ThenInclude(pgp => pgp.Permission)
                .Include(u => u.UserPermissionIndexes)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<IEnumerable<Permission>> GetDirectPermissionsAsync(int userId)
        {
            return await _context.UserPermissions
                .Where(up => up.UserId == userId)
                .Select(up => up.Permission)
                .ToListAsync();
        }

        public async Task<IEnumerable<PermissionGroup>> GetPermissionGroupsAsync(int userId)
        {
            return await _context.UserPermissionGroups
                .Where(upg => upg.UserId == userId)
                .Select(upg => upg.PermissionGroup)
                .ToListAsync();
        }

        public async Task<IEnumerable<UserGroup>> GetUserGroupsAsync(int userId)
        {
            return await _context.UserUserGroups
                .Where(uug => uug.UserId == userId)
                .Select(uug => uug.UserGroup)
                .ToListAsync();
        }

        public async Task<IEnumerable<string>> GetEffectivePermissionsAsync(int userId)
        {
            return await _context.UserPermissionIndexes
                .Where(upi => upi.UserId == userId)
                .Select(upi => upi.PermissionName)
                .ToListAsync();
        }

        public async Task AssignDirectPermissionsAsync(int userId, IEnumerable<int> permissionIds)
        {
            var existingAssignments = await _context.UserPermissions
                .Where(up => up.UserId == userId && permissionIds.Contains(up.PermissionId))
                .Select(up => up.PermissionId)
                .ToListAsync();
            Console.WriteLine($"Existing assignments for user {userId}: {string.Join(", ", existingAssignments)}");
            var newPermissionIds = permissionIds.Except(existingAssignments);
            var newAssignments = newPermissionIds.Select(permissionId => new UserPermission
            {
                UserId = userId,
                PermissionId = permissionId,
                AssignedAt = DateTime.UtcNow
            });

            await _context.UserPermissions.AddRangeAsync(newAssignments);
            await _context.SaveChangesAsync();
            await RebuildUserPermissionIndex(userId);
        }

        public async Task RemoveDirectPermissionsAsync(int userId, IEnumerable<int> permissionIds)
        {
            var assignments = await _context.UserPermissions
                .Where(up => up.UserId == userId && permissionIds.Contains(up.PermissionId))
                .ToListAsync();

            _context.UserPermissions.RemoveRange(assignments);
            await _context.SaveChangesAsync();
            await RebuildUserPermissionIndex(userId);
        }

        public async Task AssignPermissionGroupsAsync(int userId, IEnumerable<int> permissionGroupIds)
        {
            var existingAssignments = await _context.UserPermissionGroups
                .Where(upg => upg.UserId == userId && permissionGroupIds.Contains(upg.PermissionGroupId))
                .Select(upg => upg.PermissionGroupId)
                .ToListAsync();

            var newPermissionGroupIds = permissionGroupIds.Except(existingAssignments);
            var newAssignments = newPermissionGroupIds.Select(permissionGroupId => new UserPermissionGroup
            {
                UserId = userId,
                PermissionGroupId = permissionGroupId,
                AssignedAt = DateTime.UtcNow
            });

            await _context.UserPermissionGroups.AddRangeAsync(newAssignments);
            await _context.SaveChangesAsync();
            await RebuildUserPermissionIndex(userId);
        }

        public async Task RemovePermissionGroupsAsync(int userId, IEnumerable<int> permissionGroupIds)
        {
            var assignments = await _context.UserPermissionGroups
                .Where(upg => upg.UserId == userId && permissionGroupIds.Contains(upg.PermissionGroupId))
                .ToListAsync();

            _context.UserPermissionGroups.RemoveRange(assignments);
            await _context.SaveChangesAsync();
            await RebuildUserPermissionIndex(userId);
        }

        public async Task AssignUserGroupsAsync(int userId, IEnumerable<int> userGroupIds)
        {
            var existingAssignments = await _context.UserUserGroups
                .Where(uug => uug.UserId == userId && userGroupIds.Contains(uug.UserGroupId))
                .Select(uug => uug.UserGroupId)
                .ToListAsync();

            var newUserGroupIds = userGroupIds.Except(existingAssignments);
            var newAssignments = newUserGroupIds.Select(userGroupId => new UserUserGroup
            {
                UserId = userId,
                UserGroupId = userGroupId,
                AssignedAt = DateTime.UtcNow
            });

            await _context.UserUserGroups.AddRangeAsync(newAssignments);
            await _context.SaveChangesAsync();
            await RebuildUserPermissionIndex(userId);
        }

        public async Task RemoveUserGroupsAsync(int userId, IEnumerable<int> userGroupIds)
        {
            var assignments = await _context.UserUserGroups
                .Where(uug => uug.UserId == userId && userGroupIds.Contains(uug.UserGroupId))
                .ToListAsync();

            _context.UserUserGroups.RemoveRange(assignments);
            await _context.SaveChangesAsync();
            await RebuildUserPermissionIndex(userId);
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

        #region Private Helper Methods

        private async Task RebuildUserPermissionIndex(int userId)
        {
            var existingIndex = await _context.UserPermissionIndexes
                .Where(upi => upi.UserId == userId)
                .ToListAsync();
            _context.UserPermissionIndexes.RemoveRange(existingIndex);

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

        private async Task<List<Permission>> GetEffectivePermissionsForUser(int userId)
        {
            var permissions = new HashSet<Permission>(new PermissionEqualityComparer());

            try
            {
               
                var directPermissions = await _context.UserPermissions
                    .Where(up => up.UserId == userId)
                    .Include(up => up.Permission)
                    .Select(up => up.Permission)
                    .ToListAsync();

                foreach (var permission in directPermissions)
                {
                    permissions.Add(permission);
                }

                var permissionsFromUserPermissionGroups = await _context.UserPermissionGroups
                    .Where(upg => upg.UserId == userId)
                    .Include(upg => upg.PermissionGroup)
                    .ThenInclude(pg => pg.PermissionGroupPermissions)
                    .ThenInclude(pgp => pgp.Permission)
                    .SelectMany(upg => upg.PermissionGroup.PermissionGroupPermissions)
                    .Select(pgp => pgp.Permission)
                    .ToListAsync();

                foreach (var permission in permissionsFromUserPermissionGroups)
                {
                    permissions.Add(permission);
                }

                var permissionsFromUserGroups = await _context.UserUserGroups
                    .Where(uug => uug.UserId == userId)
                    .Include(uug => uug.UserGroup)
                    .ThenInclude(ug => ug.UserGroupPermissions)
                    .ThenInclude(ugp => ugp.Permission)
                    .SelectMany(uug => uug.UserGroup.UserGroupPermissions)
                    .Select(ugp => ugp.Permission)
                    .ToListAsync();

                foreach (var permission in permissionsFromUserGroups)
                {
                    permissions.Add(permission);
                }

                var permissionsFromUserGroupPermissionGroups = await _context.UserUserGroups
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

                foreach (var permission in permissionsFromUserGroupPermissionGroups)
                {
                    permissions.Add(permission);
                }

                return permissions.ToList();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error calculating effective permissions for user {userId}", ex);
            }
        }

        private class PermissionEqualityComparer : IEqualityComparer<Permission>
        {
            public bool Equals(Permission x, Permission y)
            {
                if (x == null && y == null) return true;
                if (x == null || y == null) return false;
                return x.Id == y.Id;
            }

            public int GetHashCode(Permission obj)
            {
                return obj?.Id.GetHashCode() ?? 0;
            }
        }

        #endregion
    }
}