using Hotel.PRODIGY.Core.Dtos.Auth;
using Hotel.PRODIGY.Core.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.PRODIGY.Core.Services.Contract
{
	public  interface IUserServices
	{
		Task<UserDto> LoginAsync(LoginDto login);
		Task<string> RegisterAsync(RegisterDto registerDto);
		Task<bool> CheckEmailAsync(string email);

	}
}
