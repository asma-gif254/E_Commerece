using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerece_Domain.Entities.Products;

namespace E_Commerece_Domain.Contract
{
    public interface IGenricRepository<TEntity,TKey> where TEntity : BaseEntity<TKey>   
    {
        void Add(TEntity entity);
        void Update(TEntity entity);
        void Delete(TEntity entity);
        Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default);
        Task<TEntity?> GetByIdAsync(int id, CancellationToken ct= default);
    }
}
