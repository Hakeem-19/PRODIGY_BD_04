using Hotel.PRODIGY.Core.Services.Contract;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace Hotel.PRODIGY.API.Attributes
{
	public class CachedAttribute : Attribute, IAsyncActionFilter
	{
		private readonly int expierPeriod;

		public CachedAttribute(int ExpierPeriod)
		{
			expierPeriod = ExpierPeriod;
		}
		public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
		{
			var _cacheservive = context.HttpContext.RequestServices.GetRequiredService<ICacheService>();
			var CacheKey = GetCacheKeyFromRequest(context.HttpContext.Request);
			var CacheResponse = await _cacheservive.GetCacheKeyAsync(CacheKey);

			if (!string.IsNullOrEmpty(CacheResponse))
			{
				var content = new ContentResult()
				{
					Content = CacheResponse,
					ContentType = "application/json",
					StatusCode = 200
				};
				context.Result = content;
				return;
			}

			var ExecutedEndPointContext = await next.Invoke();
			if (ExecutedEndPointContext.Result is OkObjectResult result)
			{
				await _cacheservive.SetCacheKeyAsync(CacheKey, result.Value, TimeSpan.FromMinutes(expierPeriod));
			}

		}

		private string GetCacheKeyFromRequest(HttpRequest request)
		{
			var Key = new StringBuilder();
			Key.Append(request.Path);
			foreach (var (key, value) in request.Query.OrderBy(x => x.Key))
			{
				Key.Append($"|{key}-{value}");
			}
			return Key.ToString();
		}
	}
}
