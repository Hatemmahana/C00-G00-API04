using Domain.Entities.BasketModule;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Presistence.Repositories
{
    public class BasketRepository(IConnectionMultiplexer _connection) : IBasketRepository
    {
        private readonly IDatabase _database = _connection.GetDatabase();
        public async Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? timeTolive = null)
        {
            var jsonBasket = JsonSerializer.Serialize(basket);
            var result = await _database.StringSetAsync(basket.Id, jsonBasket, timeTolive ?? TimeSpan.FromDays(30));
            return result ? await GetBasketAsync(basket.Id) : null;
        }
        public async Task<bool> DeleteBasketAsync(string Id)
    => await _database.KeyDeleteAsync(Id);

        public async Task<CustomerBasket?> GetBasketAsync(string Id)
        {
            var result = await _database.StringGetAsync(Id);
            if (result.IsNullOrEmpty)    return null;
            return JsonSerializer.Deserialize<CustomerBasket>(result!);
        }
          
        
    
    }
}
