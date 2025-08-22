using Microsoft.EntityFrameworkCore;
using ACL.Data;
using ACL.Models;
using ACL.Repositories.Interfaces;

namespace ACL.Repositories
{
    public class UserGroupRepository : GenericRepository<UserGroup>, IUserGroupRepository
    {
        public UserGroupRepository(ACLDbContext context) : base(context) { }

        public async Task<UserGroup> GetWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(ug => ug.UserUserGroups)
                .ThenInclude(uug => uug.User)
                .Include(ug => ug.UserGroupPermissions)
                .ThenInclude(ugp => ugp.Permission)
                .Include(ug => ug.UserGroupPermissionGroups)
                .ThenInclude(ugpg => ugpg.PermissionGroup)
                .FirstOrDefaultAsync(ug => ug.Id == id);
        }

        public async Task<IEnumerable<User>> GetUsersAsync(int userGroupId)
        {
            return await _context.UserUserGroups
                .Where(uug => uug.UserGroupId == userGroupId)
                .Select(uug => uug.User)
                .ToListAsync();
        }

        public async Task<IEnumerable<Permission>> GetPermissionsAsync(int userGroupId)
        {
            return await _context.UserGroupPermissions
                .Where(ugp => ugp.UserGroupId == userGroupId)
                .Select(ugp => ugp.Permission)
                .ToListAsync();
        }

        public async Task<IEnumerable<PermissionGroup>> GetPermissionGroupsAsync(int userGroupId)
        {
            return await _context.UserGroupPermissionGroups
                .Where(ugpg => ugpg.UserGroupId == userGroupId)
                .Select(ugpg => ugpg.PermissionGroup)
                .ToListAsync();
        }

        public async Task AssignUsersAsync(int userGroupId, IEnumerable<int> userIds)
        {
            var existingAssignments = await _context.UserUserGroups
                .Where(uug => uug.UserGroupId == userGroupId && userIds.Contains(uug.UserId))
                .Select(uug => uug.UserId)
                .ToListAsync();

            var newUserIds = userIds.Except(existingAssignments);
            var newAssignments = newUserIds.Select(userId => new UserUserGroup
            {
                UserGroupId = userGroupId,
                UserId = userId,
                AssignedAt = DateTime.UtcNow
            });

            await _context.UserUserGroups.AddRangeAsync(newAssignments);
            await _context.SaveChangesAsync();

            foreach (var userId in newUserIds)
            {
                await RebuildUserPermissionIndex(userId);
            }
        }

        public async Task RemoveUsersAsync(int userGroupId, IEnumerable<int> userIds)
        {
            var assignments = await _context.UserUserGroups
                .Where(uug => uug.UserGroupId == userGroupId && userIds.Contains(uug.UserId))
                .ToListAsync();

            _context.UserUserGroups.RemoveRange(assignments);
            await _context.SaveChangesAsync();

            foreach (var userId in userIds)
            {
                await RebuildUserPermissionIndex(userId);
            }
        }

        public async Task AssignPermissionsAsync(int userGroupId, IEnumerable<int> permissionIds)
        {
            var existingAssignments = await _context.UserGroupPermissions
                .Where(ugp => ugp.UserGroupId == userGroupId && permissionIds.Contains(ugp.PermissionId))
                .Select(ugp => ugp.PermissionId)
                .ToListAsync();

            var newPermissionIds = permissionIds.Except(existingAssignments);
            var newAssignments = newPermissionIds.Select(permissionId => new UserGroupPermission
            {
                UserGroupId = userGroupId,
                PermissionId = permissionId,
                AssignedAt = DateTime.UtcNow
            });

            await _context.UserGroupPermissions.AddRangeAsync(newAssignments);
            await _context.SaveChangesAsync();

            await RebuildPermissionIndexForUserGroup(userGroupId);
        }

        public async Task RemovePermissionsAsync(int userGroupId, IEnumerable<int> permissionIds)
        {
            var assignments = await _context.UserGroupPermissions
                .Where(ugp => ugp.UserGroupId == userGroupId && permissionIds.Contains(ugp.PermissionId))
                .ToListAsync();

            _context.UserGroupPermissions.RemoveRange(assignments);
            await _context.SaveChangesAsync();

            await RebuildPermissionIndexForUserGroup(userGroupId);
        }

        public async Task AssignPermissionGroupsAsync(int userGroupId, IEnumerable<int> permissionGroupIds)
        {
            var existingAssignments = await _context.UserGroupPermissionGroups
                .Where(ugpg => ugpg.UserGroupId == userGroupId && permissionGroupIds.Contains(ugpg.PermissionGroupId))
                .Select(ugpg => ugpg.PermissionGroupId)
                .ToListAsync();

            var newPermissionGroupIds = permissionGroupIds.Except(existingAssignments);
            var newAssignments = newPermissionGroupIds.Select(permissionGroupId => new UserGroupPermissionGroup
            {
                UserGroupId = userGroupId,
                PermissionGroupId = permissionGroupId,
                AssignedAt = DateTime.UtcNow
            });

            await _context.UserGroupPermissionGroups.AddRangeAsync(newAssignments);
            await _context.SaveChangesAsync();

            await RebuildPermissionIndexForUserGroup(userGroupId);
        }

        public async Task RemovePermissionGroupsAsync(int userGroupId, IEnumerable<int> permissionGroupIds)
        {
            var assignments = await _context.UserGroupPermissionGroups
                .Where(ugpg => ugpg.UserGroupId == userGroupId && permissionGroupIds.Contains(ugpg.PermissionGroupId))
                .ToListAsync();

            _context.UserGroupPermissionGroups.RemoveRange(assignments);
            await _context.SaveChangesAsync();

            await RebuildPermissionIndexForUserGroup(userGroupId);
        }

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

        private async Task RebuildPermissionIndexForUserGroup(int userGroupId)
        {
            var userIds = await _context.UserUserGroups
                .Where(uug => uug.UserGroupId == userGroupId)
                .Select(uug => uug.UserId)
                .ToListAsync();

            foreach (var userId in userIds)
            {
                await RebuildUserPermissionIndex(userId);
            }
        }

        private async Task<List<Permission>> GetEffectivePermissionsForUser(int userId)
        {
            var permissions = new HashSet<Permission>();

            var directPermissions = await _context.UserPermissions
                .Where(up => up.UserId == userId)
                .Select(up => up.Permission)
                .ToListAsync();
            foreach (var permission in directPermissions)
                permissions.Add(permission);

            var userPermissionGroups = await _context.UserPermissionGroups
                .Where(upg => upg.UserId == userId)
                .SelectMany(upg => upg.PermissionGroup.PermissionGroupPermissions)
                .Select(pgp => pgp.Permission)
                .ToListAsync();
            foreach (var permission in userPermissionGroups)
                permissions.Add(permission);

            var userGroupPermissions = await _context.UserUserGroups
                .Where(uug => uug.UserId == userId)
                .SelectMany(uug => uug.UserGroup.UserGroupPermissions)
                .Select(ugp => ugp.Permission)
                .ToListAsync();
            foreach (var permission in userGroupPermissions)
                permissions.Add(permission);

            var userGroupPermissionGroups = await _context.UserUserGroups
                .Where(uug => uug.UserId == userId)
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
