using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using E_Commerece_Domain.Contract;
using E_Commerece_Domain.Entities.Products;
using E_Commerece_Infracstrucure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging;

namespace E_Commerece_Infracstrucure.DataSeeding
{
    public class CatalogDataSeeder(StoreDbContext dbContext, ILogger logger) : IDataSeeder
    {
        public async Task SeddDataAsync(CancellationToken ct = default)
        {
            try
            {

                var pendingmigration = await dbContext.Database.GetPendingMigrationsAsync(ct);
                if (pendingmigration.Any())
                    await dbContext.Database.MigrateAsync();
                //seeding
                //path
                var seedroot = Path.Combine(AppContext.BaseDirectory, "DataSeed");

                var path = Path.Combine(seedroot, "Products. json");
            }

            catch
            {

            }

        }

        private async Task SeedIfEmptyAsync<T, Tkey>(string rootpath, string filename, CancellationToken ct = default) where T : BaseEntity<Tkey>
        {
            if (!await dbContext.Set<T>().AnyAsync())
            {
                logger.LogInformation("Table already has data");
                return;
            }

            var filepath = Path.Combine(rootpath, filename);
            if (!File.Exists(filepath))
            {
                logger.LogWarning("File not exist");
                return;
            }
            using FileStream filestram = File.OpenRead(filepath);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };

            var items = await JsonSerializer.DeserializeAsync<List<T>>(filestram, options, ct);
            if (items?.Any() ?? false)
                dbContext.Set<T>().AddRange(items);

        }
       }
    }

