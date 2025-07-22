using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.PRODIGY.Core.Dtos.Auth
{
	public class RegisterDto
	{
		[Required(ErrorMessage = "Email Is Required")]
		[EmailAddress]
		public string Email { get; set; }

		[Required(ErrorMessage = "DisplayName Is Required")]
		public string DisplayName { get; set; }
		[Required(ErrorMessage = "Age is required")]
		[Range(18, 100)]
		public int Age { get; set; }
		[Required(ErrorMessage = "Password Is Required")]
		[DataType(DataType.Password)]
		public string Password { get; set; }
	}
}
