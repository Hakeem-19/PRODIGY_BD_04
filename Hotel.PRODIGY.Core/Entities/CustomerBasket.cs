using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.PRODIGY.Core.Entities
{
	public class CustomerBasket
	{
		public string Id { get; set; }
		public List<BasketIteams> Items { get; set; }
		public int? DeliveryMethodId { get; set; }
		public string? PaymentIntentId { get; set; }
		public string? ClientSecret { get; set; }
	}
}
