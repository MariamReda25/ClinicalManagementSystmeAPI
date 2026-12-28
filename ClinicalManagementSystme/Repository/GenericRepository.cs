using ClinicalManagementSystme.Contexts;
using ClinicalManagementSystme.Entities;
using ClinicalManagementSystme.Repository.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ClinicalManagementSystme.Repository
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity:BaseEntity
    {
        protected readonly ClinicContext _context;
        private readonly DbSet<TEntity> _set;

        public GenericRepository(ClinicContext context)
        {
            _context = context;
            _set = _context.Set<TEntity>();
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await _set.AsNoTracking().ToListAsync();
        }

        public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _set.FindAsync([id],ct);
        }
        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
             _set.Add(entity);
            return await SaveAllChangesAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        {
           return await _set.AnyAsync(predicate, ct);
        }

        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
             _set.Remove(entity);
            return await SaveAllChangesAsync(ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAllChangesAsync(ct);
        }
        public async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool Tracking = false, CancellationToken ct = default)
        {
            return (Tracking? await _set.FirstOrDefaultAsync(predicate, ct):
                              await _set.AsNoTracking().FirstOrDefaultAsync(predicate, ct));
        }

    
        private async Task<int> SaveAllChangesAsync(CancellationToken ct=default)
        {
            try
            {
              return  await _context.SaveChangesAsync(ct);
            }catch(DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
