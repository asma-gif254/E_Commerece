using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerece_Domain.Entities.Products;
using Microsoft.EntityFrameworkCore;


namespace E_Commerece_Infracstrucure.Data
{
   public class StoreDbContext (DbContextOptions<StoreDbContext>options): DbContext(options)
    {
        public DbSet<Product> products { get; set; }
        public DbSet<ProductBrand> productBrands { get; set; }
        public DbSet<ProductType> productTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(StoreDbContext).Assembly);
        }
    }
}
