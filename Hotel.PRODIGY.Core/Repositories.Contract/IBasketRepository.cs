using Hotel.PRODIGY.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.PRODIGY.Core.Repositories.Contract
{
	public interface IBasketRepository
	{
		public Task<bool> DeleteBasketAsync(string Id);
		public Task<CustomerBasket> GetBasketAsync(string Id);
		public Task<CustomerBasket> UpdateBasketAsync(CustomerBasket customer);
	}
}
