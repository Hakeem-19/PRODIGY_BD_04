using Hotel.PRODIGY.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.PRODIGY.Core.Dtos.Basket
{
	public  class BasketDto
	{
		public string Id { get; set; }
		public List<BasketIteams> Items { get; set; }
		public int? DeliveryMethodId { get; set; }
		public string? PaymentIntent { get; set; }
		public string? ClientSecret { get; set; }
	}
}
