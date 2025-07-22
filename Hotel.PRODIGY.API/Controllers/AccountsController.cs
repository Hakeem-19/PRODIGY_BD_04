using AutoMapper;
using Hotel.PRODIGY.Core.Dtos.Auth;
using Hotel.PRODIGY.Core.Entities.Identity;
using Hotel.PRODIGY.Core.Services.Contract;
using Hotel.PRODIGY.Services.Users;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.PRODIGY.API.Controllers
{

	public class AccountsController : BaseController
	{
		private readonly IUserServices _user;
		

		public AccountsController(IUserServices user)
		{
			_user = user;
			
		}

		[HttpPost("login")]
		public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
		{
			var user = await _user.LoginAsync(loginDto);
			if (user == null) return Unauthorized();
			return Ok(user);
		}

		[HttpPost("register")]
		public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
		{
			var user = await _user.RegisterAsync(registerDto);
			if (user == null) return BadRequest();
			return Ok(user);
		}

	}
}
