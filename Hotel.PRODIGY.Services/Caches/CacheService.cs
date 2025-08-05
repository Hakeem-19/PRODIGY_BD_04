using Hotel.PRODIGY.Core.Services.Contract;
using Microsoft.EntityFrameworkCore.Storage;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Hotel.PRODIGY.Services.Caches
{
	public class CacheService : ICacheService
	{
		private StackExchange.Redis.IDatabase _database;
		public CacheService(IConnectionMultiplexer redis)
		{

			_database = redis.GetDatabase();
		}
		public async Task<string> GetCacheKeyAsync(string Key)
		{
			var cacheResponse = await _database.StringGetAsync(Key);
			if (cacheResponse.IsNullOrEmpty) return null;
			return cacheResponse.ToString();


		}

		public async Task SetCacheKeyAsync(string Key, object response, TimeSpan ExpierTime)
		{
			if (response is null) return;
			var obtion = new JsonSerializerOptions() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
			await _database.StringSetAsync(Key, JsonSerializer.Serialize(response, obtion), ExpierTime);
		}
	}
}

