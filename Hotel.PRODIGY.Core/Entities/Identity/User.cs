using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.PRODIGY.Core.Entities.Identity
{
	public class User<Tk ,TValue>
	{
		public Guid Id { get; set; } 
		public string Name { get; set; }
		public string Email { get; set; }
		public int Age { get; set; }

		public Dictionary<Tk,TValue> Users { get; set; } = new Dictionary<Tk,TValue>();
	}
}
