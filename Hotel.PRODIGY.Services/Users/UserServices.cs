using Hotel.PRODIGY.Core;
using Hotel.PRODIGY.Core.Dtos.Auth;
using Hotel.PRODIGY.Core.Entities.Identity;
using Hotel.PRODIGY.Core.Services.Contract;
using Hotel.PRODIGY.Repository.Data.Context;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.PRODIGY.Services.Users
{
	public class UserServices : IUserServices
	{

		private readonly UserManager<User> _userManger;
		private readonly SignInManager<User> _signInManager;
		private readonly ITokenServices _token;
	

		public UserServices(UserManager<User> user,
			SignInManager<User> signInManager
			, ITokenServices token, RoleManager<IdentityRole> roleManager)
		{
			_userManger = user;
			_signInManager = signInManager;
			_token = token;
			
		}


		public async Task<UserDto> LoginAsync(LoginDto login)
		{
			var user = await _userManger.FindByEmailAsync(login.Email);
			if (user == null) return null;
			var result = await _signInManager.CheckPasswordSignInAsync(user, login.Password, false);
			if (!result.Succeeded) return null;
			var userRole = await _userManger.GetRolesAsync(user);

			return new UserDto()
			{
				Email = user.Email,
				DisplayName = user.DisplayName,
				Age = user.Age,
				Token = await _token.CreateTokenAsync(user, _userManger),
				
			};

		}

		public async Task<string> RegisterAsync(RegisterDto registerDto)
		{
			if (await CheckEmailAsync(registerDto.Email)) return null;

			var user = new User()
			{
				Email = registerDto.Email,
				DisplayName = registerDto.DisplayName,
		     	Age = registerDto.Age,
				UserName = registerDto.Email.Split("@")[0],


			};
		

			var result = await _userManger.CreateAsync(user, registerDto.Password);
		

			if (!result.Succeeded) return null;

			return $" User: {registerDto.DisplayName} is Created Try to login ";


		}
		public async Task<bool> CheckEmailAsync(string email)
		{
			return await _userManger.FindByEmailAsync(email) is not null;
		}

	}
}
