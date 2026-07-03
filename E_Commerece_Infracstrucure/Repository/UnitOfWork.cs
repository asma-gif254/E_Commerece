using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerece_Domain.Contract;
using E_Commerece_Domain.Entities.Products;
using E_Commerece_Infracstrucure.Data;

namespace E_Commerece_Infracstrucure.Repository
{
    public class UnitOfWork (StoreDbContext dbContext): IUnitOfWork
    {
        private readonly Dictionary <string,object> repositories =[] ;
        public IGenricRepository<TEntity, Tkey> GetRepository<TEntity, Tkey>() where TEntity : BaseEntity<Tkey>
        {
            var typename=typeof(TEntity).Name;
            if(repositories.TryGetValue(typename, out object? value))
                return (IGenricRepository<TEntity, Tkey >) value;
            else
            {
                var repo= new GenericRepository<TEntity,Tkey>(dbContext);
                repositories[typename]= repo;
                return repo;
            }
        }

        public Task<int> SaveChangesAsync(CancellationToken ct = default)
            =>dbContext.SaveChangesAsync(ct);
        }
    }


