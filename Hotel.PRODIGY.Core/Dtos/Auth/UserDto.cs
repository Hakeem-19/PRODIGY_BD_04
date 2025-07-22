using Hotel.PRODIGY.Core.Entities.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.PRODIGY.Core.Dtos.Auth
{
	public class UserDto
	{

		[MinLength(4)]
		public string DisplayName { get; set; }

		[Required(ErrorMessage ="Email is Required")]
		[EmailAddress]
		public string Email { get; set; }

		[Required(ErrorMessage ="Age is required")]
		[Range(18,100)]
		public int Age { get; set; }
		public string Token { get; set; }	

	}
}
