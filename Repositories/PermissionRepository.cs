using Microsoft.EntityFrameworkCore;
using ACL.Data;
using ACL.Models;
using ACL.Repositories.Interfaces;

namespace ACL.Repositories
{
    public class PermissionRepository : GenericRepository<Permission>, IPermissionRepository
    {
        public PermissionRepository(ACLDbContext context) : base(context) { }

        public async Task<Permission> GetByNameAsync(string name)
        {
            return await _dbSet.FirstOrDefaultAsync(p => p.Name == name);
        }

        public async Task<bool> ExistsByNameAsync(string name)
        {
            return await _dbSet.AnyAsync(p => p.Name == name);
        }

        public async Task<IEnumerable<Permission>> GetByNamesAsync(IEnumerable<string> names)
        {
            return await _dbSet.Where(p => names.Contains(p.Name)).ToListAsync();
        }
    }
}