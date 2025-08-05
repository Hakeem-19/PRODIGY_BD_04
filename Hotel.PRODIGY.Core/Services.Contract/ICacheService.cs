using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.PRODIGY.Core.Services.Contract
{
	public interface ICacheService
	{
		Task<string> GetCacheKeyAsync(string Key);
		Task SetCacheKeyAsync(string Key, object response, TimeSpan ExpierTime);
	}
}
