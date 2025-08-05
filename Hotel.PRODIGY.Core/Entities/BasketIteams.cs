using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.PRODIGY.Core.Entities
{
	public class BasketIteams
	{
		[Required]
		public int Id { get; set; }
		[Required]
		public string Name { get; set; }
		[Required]
		public string PictureUrl { get; set; }
		[Required]
		public string Category { get; set; }
		[Required]
		[Range(0.1, double.MaxValue, ErrorMessage = "Price Can't Be Zero")]
		public decimal Price { get; set; }
		[Required]
		[Range(1, int.MaxValue, ErrorMessage = "Quantity Must be 1 Iteam at Least  ")]
		public int Quantity { get; set; }
	}
}
