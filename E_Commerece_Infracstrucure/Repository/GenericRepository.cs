using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerece_Domain.Contract;
using E_Commerece_Domain.Entities.Products;
using E_Commerece_Infracstrucure.Data;
using Microsoft.EntityFrameworkCore;

namespace E_Commerece_Infracstrucure.Repository
{
    public class GenericRepository<TEntity, Tkey>(StoreDbContext dbContext) : IGenricRepository<TEntity, Tkey> where TEntity : BaseEntity<Tkey>
    {
        public void Add(TEntity entity)=>dbContext.Set<TEntity>().Add(entity);
       

        public void Delete(TEntity entity)=> dbContext.Set<TEntity>().Remove(entity);

        public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default) => await dbContext.Set<TEntity>().ToListAsync(ct);

        public async Task<TEntity> GetByIdAsync(int id, CancellationToken ct = default) =>await dbContext.Set<TEntity>().FindAsync(id,ct);

        public void Update(TEntity entity) => dbContext.Set<TEntity>().Update(entity);
    }
}
