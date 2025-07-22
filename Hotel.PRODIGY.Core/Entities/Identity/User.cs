using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.PRODIGY.Core.Entities.Identity
{
	public class User : IdentityUser
	{
		public string DisplayName { get; set; }
		public int Age { get; set; }

	}
}
