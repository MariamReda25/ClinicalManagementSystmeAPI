using ClinicalManagementSystme.Entities;
using System.Linq.Expressions;

namespace ClinicalManagementSystme.Repository.Contract
{
    public interface IGenericRepository<TEntity> where TEntity:BaseEntity
    {
        Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default);
        Task<int> AddAsync(TEntity entity, CancellationToken ct = default);
        Task<int> UpdateAsync( CancellationToken ct = default);
        Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);
        Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate,bool Tracking=false, CancellationToken ct = default);

    }
}
