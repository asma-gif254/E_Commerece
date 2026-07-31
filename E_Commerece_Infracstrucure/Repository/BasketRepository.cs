using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece_Infracstrucure.Repository
{
    using System.Text.Json;
    using E_Commerece_Application.Contracts;
    using E_Commerece_Domain.Entities.Products;
    using Microsoft.EntityFrameworkCore.Storage;
    namespace E_Commerece_Infrastructure.Repositories
    {
        public class BasketRepository : IBasketRepository
        {
            private readonly IDatabase _database;

            public BasketRepository(IConnectionMultiplexer redis)
            {
                _database = redis.GetDatabase();
                Redis = redis;
            }

            public IConnectionMultiplexer Redis { get; }

            public async Task<bool> DeleteBasketAsync(string basketId)
            {
                return await _database.KeyDeleteAsync(basketId);
            }

            public async Task<CustomerBasket?> GetBasketAsync(string basketId)
            {
                var data = await _database.StringGetAsync(basketId);
                return data.IsNullOrEmpty ? null : JsonSerializer.Deserialize<CustomerBasket>(data!);
            }

            public async Task<CustomerBasket?> UpdateBasketAsync(CustomerBasket basket)
            {
                var created = await _database.StringSetAsync(basket.Id,
                    JsonSerializer.Serialize(basket), TimeSpan.FromDays(30));

                if (!created) return null;

                return await GetBasketAsync(basket.Id);
            }
        }

        public interface IConnectionMultiplexer
        {
            IDatabase? GetDatabase();
        }
    }
}