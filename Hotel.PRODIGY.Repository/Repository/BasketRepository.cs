using Hotel.PRODIGY.Core.Entities;
using Hotel.PRODIGY.Core.Repositories.Contract;
using Microsoft.EntityFrameworkCore.Storage;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using IDatabase = StackExchange.Redis.IDatabase;

namespace Hotel.PRODIGY.Repository.Repository
{
	public class BasketRepository : IBasketRepository
	{
		private IDatabase _database;

		public BasketRepository(IConnectionMultiplexer redis)
		{

			_database = redis.GetDatabase();
		}

		public Task<bool> DeleteBasketAsync(string Id)
		{
			return _database.KeyDeleteAsync(Id);
		}

		public async Task<CustomerBasket?> GetBasketAsync(string Id)
		{
			var basket = await _database.StringGetAsync(Id);
			return basket.IsNullOrEmpty ? null : JsonSerializer.Deserialize<CustomerBasket>(basket);
		}

		public async Task<CustomerBasket?> UpdateBasketAsync(CustomerBasket customer)
		{
			var CreatedOrUpdatedBasket = await _database.StringSetAsync(customer.Id, JsonSerializer.Serialize(customer), TimeSpan.FromDays(30));
			if (CreatedOrUpdatedBasket == false) return null;

			return await GetBasketAsync(customer.Id);

		}
	}
}
