using ACL.Models;

namespace ACL.Repositories.Interfaces
{
    public interface IPermissionRepository : IGenericRepository<Permission>
    {
        Task<Permission> GetByNameAsync(string name);
        Task<bool> ExistsByNameAsync(string name);
        Task<IEnumerable<Permission>> GetByNamesAsync(IEnumerable<string> names);
    }
}
