using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerece_Domain.Entities.Products;

namespace E_Commerece_Domain.Contract
{
    public interface IUnitOfWork
    {
        Task<int>SaveChangesAsync(CancellationToken ct=default);
        IGenricRepository<TEntity,Tkey>GetRepository<TEntity,Tkey>()where TEntity : BaseEntity<Tkey>;
    }
}
